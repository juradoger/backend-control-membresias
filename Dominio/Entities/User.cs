using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dominio.Entities;

namespace Dominio.Entities
{
    public class User
    {
        [Key]
        public Guid Id { get; set; }

        // Datos básicos
        [Required(ErrorMessage = "Los nombres son obligatorios.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Los nombres deben tener entre 2 y 100 caracteres.")]
        public string Nombres { get; set; } = null!;

        [Required(ErrorMessage = "Los apellidos son obligatorios.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Los apellidos deben tener entre 2 y 100 caracteres.")]
        public string Apellidos { get; set; } = null!;

        [Required(ErrorMessage = "El email es obligatorio.")]
        [EmailAddress(ErrorMessage = "El email no tiene un formato válido.")]
        [StringLength(256, ErrorMessage = "El email no puede exceder 256 caracteres.")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        public string PasswordHash { get; set; } = null!;

        [Phone(ErrorMessage = "El teléfono no tiene un formato válido.")]
        [StringLength(20, ErrorMessage = "El teléfono no puede exceder 20 caracteres.")]
        public string? Telefono { get; set; }

        [Url(ErrorMessage = "La imagen de perfil debe ser una URL válida.")]
        public string? ImagenPerfil { get; set; }

        // Estado
        public bool EsActivo { get; set; } = true;

        [Required]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public DateTime? UltimoAcceso { get; set; }

        // Relaciones
        public Socio? Socio { get; set; }  // 1:1 - puede ser null si no es socio
        public ICollection<UserRole> Roles { get; set; } = new List<UserRole>();
        public ICollection<Membresia> Membresias { get; set; } = new List<Membresia>();
        public ICollection<Pagos> Pagos { get; set; } = new List<Pagos>();
        public ICollection<Notificaciones> Notificaciones { get; set; } = new List<Notificaciones>();

        // Métodos de ayuda (opcional)
        public bool EsAdmin() => Roles.Any(r => r.Role.Nombre == "Admin");
        public bool EsSocio() => Roles.Any(r => r.Role.Nombre == "Socio");
    }
}
