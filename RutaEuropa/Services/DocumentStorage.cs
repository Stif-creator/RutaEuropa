namespace RutaEuropa.Services
{
    // Guarda y lee los documentos que suben los estudiantes.
    //
    // Reglas de seguridad (simples y explicables):
    //  1. Los archivos van a App_Data/uploads/{userId}/, FUERA de wwwroot: nadie puede abrirlos
    //     escribiendo la URL; solo se descargan por un controlador que revisa quién es el usuario.
    //  2. Solo PDF, JPG y PNG, de hasta 5 MB.
    //  3. No se confía en el nombre ni en el tipo que manda el navegador: se revisan los primeros
    //     bytes del archivo ("firma") para comprobar que de verdad es un PDF o una imagen.
    //  4. En el disco se guarda con un nombre aleatorio (GUID), nunca con el nombre original.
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

        private readonly string _root;

        public DocumentStorage(IWebHostEnvironment env)
        {
            _root = Path.Combine(env.ContentRootPath, "App_Data", "uploads");
        }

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
            string folder = UserFolder(userId);
            Directory.CreateDirectory(folder);

            await using (var stream = new FileStream(Path.Combine(folder, storedName), FileMode.CreateNew))
            {
                await file.CopyToAsync(stream);
            }

            return (storedName, ContentTypes[ext]);
        }

        // Ruta completa en disco, o null si no existe. El nombre se limpia para evitar "../" (path traversal).
        public string? GetPath(int userId, string? storedFileName)
        {
            if (string.IsNullOrEmpty(storedFileName)) return null;
            string path = Path.Combine(UserFolder(userId), Path.GetFileName(storedFileName));
            return File.Exists(path) ? path : null;
        }

        public void Delete(int userId, string? storedFileName)
        {
            string? path = GetPath(userId, storedFileName);
            if (path != null) File.Delete(path);
        }

        // Nombre "limpio" para mostrar (sin carpetas y con un largo razonable).
        public static string CleanDisplayName(string fileName)
        {
            string name = Path.GetFileName(fileName);
            return name.Length <= 200 ? name : name[^200..];
        }

        private string UserFolder(int userId) => Path.Combine(_root, userId.ToString());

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
