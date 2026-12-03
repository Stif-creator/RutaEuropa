using System.ComponentModel.DataAnnotations;

namespace RutaEuropa.Models
{
    // Llave biométrica (passkey / WebAuthn) registrada por un usuario.
    // IMPORTANTE: la huella NUNCA llega al servidor. El teléfono o la PC guardan una llave PRIVADA
    // que solo se "desbloquea" con la huella (o Windows Hello); aquí guardamos solo la llave PÚBLICA,
    // que sirve para comprobar la firma que el dispositivo hace cada vez que el usuario pone el dedo.
    public class UserCredential
    {
        [Key]
        public int UserCredentialId { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }

        // Identificador que el dispositivo le dio a esta llave (bytes). Único en todo el sistema.
        [Required]
        [MaxLength(1024)]
        public byte[] CredentialId { get; set; } = Array.Empty<byte>();

        // Llave pública en formato estándar SPKI (la entrega el navegador con getPublicKey()).
        [Required]
        public byte[] PublicKey { get; set; } = Array.Empty<byte>();

        // Algoritmo de la firma: -7 = ES256 (curva elíptica), -257 = RS256 (RSA).
        public int Algorithm { get; set; }

        // Contador de usos que lleva el dispositivo: si alguna vez retrocede, la llave pudo ser clonada.
        public long SignCount { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre del dispositivo debe tener entre 2 y 100 caracteres.")]
        [Display(Name = "Dispositivo")]
        public string DeviceName { get; set; } = string.Empty;

        [Display(Name = "Registrado el")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "Último uso")]
        public DateTime? LastUsedAt { get; set; }
    }
}
