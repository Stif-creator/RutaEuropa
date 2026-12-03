using System.Net;
using System.Net.Http.Headers;

namespace RutaEuropa.Services
{
    // Guarda y lee los documentos que suben los estudiantes.
    //
    // DÓNDE se guardan:
    //  - En la NUBE, en Supabase Storage (gratis hasta 1 GB), si están configurados Supabase:Url y
    //    Supabase:ServiceRoleKey (con `dotnet user-secrets`, ver README). El "bucket" es PRIVADO:
    //    nadie puede abrir un archivo con un enlace; siempre pasa por nuestro controlador, que revisa
    //    si eres el dueño o el asesor.
    //  - Si no hay configuración de Supabase, en el disco: App_Data/uploads/{userId}/ (fuera de wwwroot).
    //
    // Reglas de seguridad (iguales en los dos casos):
    //  1. Solo PDF, JPG y PNG, de hasta 5 MB.
    //  2. No se confía en el nombre ni en el tipo que manda el navegador: se revisan los primeros
    //     bytes del archivo ("firma") para comprobar que de verdad es un PDF o una imagen.
    //  3. Se guarda con un nombre aleatorio (GUID), nunca con el nombre original.
    //
    // La API de Supabase Storage se usa con HttpClient (peticiones HTTP normales), sin paquetes extra.
    public class DocumentStorage
    {
        public const long MaxBytes = 5 * 1024 * 1024; // 5 MB
        public const string AcceptAttribute = ".pdf,.jpg,.jpeg,.png,application/pdf,image/jpeg,image/png";

        private static readonly Dictionary<string, string> ContentTypes = new()
        {
            [".pdf"] = "application/pdf",
            [".jpg"] = "image/jpeg",
            [".jpeg"] = "image/jpeg",
            [".png"] = "image/png"
        };

        private readonly HttpClient _http;
        private readonly string _localRoot;
        private readonly string? _supabaseUrl;
        private readonly string? _serviceKey;
        private readonly string _bucket;

        public DocumentStorage(HttpClient http, IWebHostEnvironment env, IConfiguration config)
        {
            _http = http;
            _localRoot = Path.Combine(env.ContentRootPath, "App_Data", "uploads");
            _supabaseUrl = config["Supabase:Url"]?.TrimEnd('/');
            _serviceKey = config["Supabase:ServiceRoleKey"];
            _bucket = string.IsNullOrWhiteSpace(config["Supabase:Bucket"]) ? "documentos" : config["Supabase:Bucket"]!;

            if (UsesSupabase)
            {
                // La llave secreta solo vive en el servidor: nunca se envía al navegador.
                // Supabase acepta dos formatos: la llave nueva "sb_secret_..." (va solo en "apikey") y la
                // clásica "service_role" (un JWT que empieza con "eyJ", que además va como Bearer).
                _http.DefaultRequestHeaders.Add("apikey", _serviceKey);
                if (_serviceKey!.StartsWith("eyJ"))
                    _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _serviceKey);
                _http.Timeout = TimeSpan.FromSeconds(30);
            }
        }

        // true = los archivos van a Supabase Storage; false = al disco local.
        public bool UsesSupabase => !string.IsNullOrWhiteSpace(_supabaseUrl) && !string.IsNullOrWhiteSpace(_serviceKey);

        // Devuelve un mensaje de error en español, o null si el archivo es válido.
        public string? Validate(IFormFile? file)
        {
            if (file == null || file.Length == 0)
                return "Elige un archivo para subir.";
            if (file.Length > MaxBytes)
                return "El archivo es demasiado grande: el máximo es 5 MB.";

            string ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!ContentTypes.ContainsKey(ext))
                return "Solo se aceptan archivos PDF, JPG o PNG.";

            if (!HasValidSignature(file, ext))
                return "El archivo no parece un PDF o una imagen válida. Vuelve a exportarlo e inténtalo de nuevo.";

            return null;
        }

        // Guarda el archivo (ya validado) y devuelve el nombre seguro y el tipo de contenido.
        public async Task<(string StoredFileName, string ContentType)> SaveAsync(int userId, IFormFile file)
        {
            string ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            string storedName = Guid.NewGuid().ToString("N") + ext;
            string contentType = ContentTypes[ext];

            if (UsesSupabase)
            {
                // POST {url}/storage/v1/object/{bucket}/{userId}/{archivo}
                await using var stream = file.OpenReadStream();
                using var content = new StreamContent(stream);
                content.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                using var response = await _http.PostAsync(ObjectUrl(userId, storedName), content);
                if (!response.IsSuccessStatusCode)
                    throw new InvalidOperationException($"Supabase Storage rechazó el archivo ({(int)response.StatusCode}): {await response.Content.ReadAsStringAsync()}");
            }
            else
            {
                string folder = Path.Combine(_localRoot, userId.ToString());
                Directory.CreateDirectory(folder);
                await using var output = new FileStream(Path.Combine(folder, storedName), FileMode.CreateNew);
                await file.CopyToAsync(output);
            }

            return (storedName, contentType);
        }

        // Lee el archivo. null si no existe.
        public async Task<byte[]?> ReadAsync(int userId, string? storedFileName)
        {
            if (string.IsNullOrEmpty(storedFileName)) return null;
            string name = Path.GetFileName(storedFileName); // evita "../" (path traversal)

            if (UsesSupabase)
            {
                // GET {url}/storage/v1/object/authenticated/{bucket}/{userId}/{archivo} (bucket privado)
                using var response = await _http.GetAsync($"{_supabaseUrl}/storage/v1/object/authenticated/{_bucket}/{userId}/{name}");
                if (response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.BadRequest) return null;
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsByteArrayAsync();
            }

            string path = Path.Combine(_localRoot, userId.ToString(), name);
            return File.Exists(path) ? await File.ReadAllBytesAsync(path) : null;
        }

        public async Task DeleteAsync(int userId, string? storedFileName)
        {
            if (string.IsNullOrEmpty(storedFileName)) return;
            string name = Path.GetFileName(storedFileName);

            if (UsesSupabase)
            {
                // DELETE {url}/storage/v1/object/{bucket}/{userId}/{archivo}. Si falla, no se rompe la subida nueva.
                using var response = await _http.DeleteAsync(ObjectUrl(userId, name));
                return;
            }

            string path = Path.Combine(_localRoot, userId.ToString(), name);
            if (File.Exists(path)) File.Delete(path);
        }

        // Nombre "limpio" para mostrar (sin carpetas y con un largo razonable).
        public static string CleanDisplayName(string fileName)
        {
            string name = Path.GetFileName(fileName);
            return name.Length <= 200 ? name : name[^200..];
        }

        private string ObjectUrl(int userId, string storedName) =>
            $"{_supabaseUrl}/storage/v1/object/{_bucket}/{userId}/{Path.GetFileName(storedName)}";

        // "Firma" (magic bytes): los primeros bytes que identifican el tipo real del archivo.
        private static bool HasValidSignature(IFormFile file, string ext)
        {
            Span<byte> header = stackalloc byte[8];
            using var stream = file.OpenReadStream();
            int read = stream.Read(header);
            if (read < 4) return false;

            return ext switch
            {
                ".pdf" => header[0] == 0x25 && header[1] == 0x50 && header[2] == 0x44 && header[3] == 0x46,  // %PDF
                ".png" => read >= 8 && header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47, // \x89PNG
                ".jpg" or ".jpeg" => header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,             // JPEG
                _ => false
            };
        }
    }
}
