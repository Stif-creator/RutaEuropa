using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using RutaEuropa.Models;

namespace RutaEuropa.Services
{
    // Verificación biométrica con WebAuthn (el estándar de las "llaves de acceso" / passkeys).
    //
    // Cómo funciona, en simple:
    //  1. El servidor genera un DESAFÍO: un número aleatorio que solo sirve una vez y caduca en 5 minutos.
    //  2. El navegador le pide al teléfono / PC que el usuario ponga la huella (o use Windows Hello).
    //  3. El dispositivo FIRMA el desafío con su llave privada (que nunca sale del dispositivo).
    //  4. El servidor comprueba la firma con la llave pública guardada. Si coincide, es el dueño.
    //
    // Se implementa con las clases de cifrado que ya trae .NET (ECDsa, RSA, SHA256), sin paquetes extra.
    // Para el registro se usa getPublicKey() del navegador, que entrega la llave pública en formato estándar
    // (SPKI), así no hace falta decodificar CBOR.
    public class WebAuthnService
    {
        public const int Es256 = -7;     // firma con curva elíptica P-256 (la más común: Windows Hello, Android, iPhone)
        public const int Rs256 = -257;   // firma RSA (algunos Windows Hello antiguos)

        private const byte FlagUserPresent = 0x01;   // el usuario tocó el sensor
        private const byte FlagUserVerified = 0x04;  // el usuario se identificó (huella, rostro o PIN)

        private static readonly TimeSpan ChallengeLifetime = TimeSpan.FromMinutes(5);
        private readonly IMemoryCache _cache;

        public WebAuthnService(IMemoryCache cache)
        {
            _cache = cache;
        }

        // ---------------- Desafíos (un solo uso) ----------------

        // purpose: "register", "login" o "verify". userId: a quién pertenece (null en el login).
        public string NewChallenge(string purpose, int? userId)
        {
            string challenge = Base64Url.Encode(RandomNumberGenerator.GetBytes(32));
            _cache.Set(Key(purpose, challenge), userId ?? 0, ChallengeLifetime);
            return challenge;
        }

        // Comprueba que el desafío existe, es del propósito correcto y del usuario correcto. Lo borra (un solo uso).
        private bool ConsumeChallenge(string purpose, string challenge, int? expectedUserId)
        {
            string key = Key(purpose, challenge);
            if (!_cache.TryGetValue(key, out int storedUserId)) return false;
            _cache.Remove(key);
            return expectedUserId == null || storedUserId == expectedUserId;
        }

        private static string Key(string purpose, string challenge) => $"webauthn:{purpose}:{challenge}";

        // ---------------- Registro de una llave nueva ----------------

        public record RegistrationResult(bool Ok, string? Error, byte[]? CredentialId, byte[]? PublicKey, int Algorithm, long SignCount);

        public RegistrationResult VerifyRegistration(RegistrationRequest req, int userId, string expectedOrigin, string rpId)
        {
            try
            {
                var clientData = ParseClientData(req.ClientDataJson);
                if (clientData.Type != "webauthn.create") return Fail("Tipo de operación incorrecto.");
                if (clientData.Origin != expectedOrigin) return Fail("El origen no coincide con este sitio.");
                if (!ConsumeChallenge("register", clientData.Challenge, userId)) return Fail("El desafío no es válido o ya caducó. Inténtalo de nuevo.");

                var auth = ParseAuthenticatorData(Base64Url.Decode(req.AuthenticatorData), rpId);
                if (auth.Error != null) return Fail(auth.Error);

                byte[] publicKey = Base64Url.Decode(req.PublicKey);
                if (!CanImport(publicKey, req.PublicKeyAlgorithm)) return Fail("El dispositivo usa un tipo de llave no soportado.");

                return new RegistrationResult(true, null, Base64Url.Decode(req.Id), publicKey, req.PublicKeyAlgorithm, auth.SignCount);
            }
            catch (Exception)
            {
                return Fail("Los datos enviados por el dispositivo no son válidos.");
            }

            static RegistrationResult Fail(string e) => new(false, e, null, null, 0, 0);
        }

        // ---------------- Comprobación (login o verificación de 30 minutos) ----------------

        public record AssertionResult(bool Ok, string? Error, long NewSignCount);

        public AssertionResult VerifyAssertion(AssertionRequest req, UserCredential credential, string purpose,
                                               int? expectedUserId, string expectedOrigin, string rpId)
        {
            try
            {
                byte[] clientDataBytes = Base64Url.Decode(req.ClientDataJson);
                var clientData = ParseClientData(req.ClientDataJson);
                if (clientData.Type != "webauthn.get") return Fail("Tipo de operación incorrecto.");
                if (clientData.Origin != expectedOrigin) return Fail("El origen no coincide con este sitio.");
                if (!ConsumeChallenge(purpose, clientData.Challenge, expectedUserId)) return Fail("El desafío no es válido o ya caducó. Inténtalo de nuevo.");

                byte[] authData = Base64Url.Decode(req.AuthenticatorData);
                var auth = ParseAuthenticatorData(authData, rpId);
                if (auth.Error != null) return Fail(auth.Error);

                // Si el dispositivo lleva contador, siempre debe aumentar (si retrocede, la llave pudo ser copiada).
                if ((auth.SignCount != 0 || credential.SignCount != 0) && auth.SignCount <= credential.SignCount)
                    return Fail("El contador del dispositivo no es válido (posible llave clonada).");

                // Lo que firma el dispositivo: authenticatorData + SHA-256(clientDataJSON).
                byte[] signedData = authData.Concat(SHA256.HashData(clientDataBytes)).ToArray();
                byte[] signature = Base64Url.Decode(req.Signature);
                if (!VerifySignature(credential.PublicKey, credential.Algorithm, signedData, signature))
                    return Fail("La firma del dispositivo no es válida.");

                return new AssertionResult(true, null, auth.SignCount);
            }
            catch (Exception)
            {
                return Fail("Los datos enviados por el dispositivo no son válidos.");
            }

            static AssertionResult Fail(string e) => new(false, e, 0);
        }

        // ---------------- Ayudantes ----------------

        private record ClientData(string Type, string Challenge, string Origin);

        private static ClientData ParseClientData(string clientDataJsonB64)
        {
            using var doc = JsonDocument.Parse(Base64Url.Decode(clientDataJsonB64));
            var root = doc.RootElement;
            return new ClientData(
                root.GetProperty("type").GetString() ?? "",
                root.GetProperty("challenge").GetString() ?? "",
                root.GetProperty("origin").GetString() ?? "");
        }

        private record AuthData(string? Error, long SignCount);

        // authenticatorData: [32 bytes hash del sitio][1 byte banderas][4 bytes contador][...]
        private static AuthData ParseAuthenticatorData(byte[] data, string rpId)
        {
            if (data.Length < 37) return new AuthData("Datos del dispositivo incompletos.", 0);
            byte[] rpIdHash = data[..32];
            if (!CryptographicOperations.FixedTimeEquals(rpIdHash, SHA256.HashData(Encoding.UTF8.GetBytes(rpId))))
                return new AuthData("La llave pertenece a otro sitio.", 0);

            byte flags = data[32];
            if ((flags & FlagUserPresent) == 0) return new AuthData("No se detectó la presencia del usuario.", 0);
            if ((flags & FlagUserVerified) == 0) return new AuthData("El dispositivo no verificó tu identidad (huella, rostro o PIN).", 0);

            long signCount = ((long)data[33] << 24) | ((long)data[34] << 16) | ((long)data[35] << 8) | data[36];
            return new AuthData(null, signCount);
        }

        private static bool CanImport(byte[] spki, int algorithm)
        {
            try
            {
                if (algorithm == Es256) { using var ec = ECDsa.Create(); ec.ImportSubjectPublicKeyInfo(spki, out _); return true; }
                if (algorithm == Rs256) { using var rsa = RSA.Create(); rsa.ImportSubjectPublicKeyInfo(spki, out _); return true; }
            }
            catch (CryptographicException) { }
            return false;
        }

        private static bool VerifySignature(byte[] spki, int algorithm, byte[] data, byte[] signature)
        {
            if (algorithm == Es256)
            {
                using var ec = ECDsa.Create();
                ec.ImportSubjectPublicKeyInfo(spki, out _);
                // WebAuthn entrega la firma ECDSA en formato DER (Rfc3279).
                return ec.VerifyData(data, signature, HashAlgorithmName.SHA256, DSASignatureFormat.Rfc3279DerSequence);
            }
            if (algorithm == Rs256)
            {
                using var rsa = RSA.Create();
                rsa.ImportSubjectPublicKeyInfo(spki, out _);
                return rsa.VerifyData(data, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            }
            return false;
        }
    }

    // Lo que manda el navegador al registrar una llave (todo en base64url).
    public class RegistrationRequest
    {
        public string Id { get; set; } = "";
        public string ClientDataJson { get; set; } = "";
        public string AuthenticatorData { get; set; } = "";
        public string PublicKey { get; set; } = "";
        public int PublicKeyAlgorithm { get; set; }
        public string? DeviceName { get; set; }
    }

    // Lo que manda el navegador al poner la huella para entrar o verificar (todo en base64url).
    public class AssertionRequest
    {
        public string Id { get; set; } = "";
        public string ClientDataJson { get; set; } = "";
        public string AuthenticatorData { get; set; } = "";
        public string Signature { get; set; } = "";
        public string? UserHandle { get; set; }
        public string? Email { get; set; }
    }

    // base64url: como base64 pero apto para URLs (sin "+", "/" ni "="). Es el formato de WebAuthn.
    public static class Base64Url
    {
        public static string Encode(byte[] bytes) =>
            Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

        public static byte[] Decode(string text)
        {
            string s = text.Replace('-', '+').Replace('_', '/');
            switch (s.Length % 4) { case 2: s += "=="; break; case 3: s += "="; break; }
            return Convert.FromBase64String(s);
        }
    }
}
