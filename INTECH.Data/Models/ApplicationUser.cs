using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace INTECH.Data
{
    // Add profile data for application users by adding properties to the ApplicationUser class
    public class ApplicationUser : IdentityUser
    {
        public bool Inactivo { get; set; }

        public string MotivoInactivo { get; set; } = string.Empty;

        public bool IsDeleted { get; set; }

        [NotMapped]
        [Required(ErrorMessage = "Este Campo Es Requerido")]
        public string NombreCompleto { get; set; } = string.Empty;

        [NotMapped]
        [Required(ErrorMessage = "Debe seleccionar un rol")]
        public string Rol { get; set; } = string.Empty;

        [NotMapped]
        [Required(ErrorMessage = "Este Campo Es Requerido")]
        [StringLength(256, MinimumLength = 3, ErrorMessage = "El usuario debe tener al menos 3 caracteres")]
        public string NombreUsuario { get; set; } = string.Empty;

        [NotMapped]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "La contraseña debe tener mínimo 6 caracteres")]
        public string? Contrasena { get; set; }

        [NotMapped]
        [Compare("Contrasena", ErrorMessage = "Las contraseñas no coinciden")]
        public string? ConfirmarContrasena { get; set; }
    }

}
