using Microsoft.AspNetCore.Identity;

namespace INTECH.Data
{
    // Add profile data for application users by adding properties to the ApplicationUser class
    public class ApplicationUser : IdentityUser
    {
        public bool Inactivo { get; set; }

        public string MotivoInactivo { get; set; } = string.Empty;

        public bool IsDeleted { get; set; }
    }

}
