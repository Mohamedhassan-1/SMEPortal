using Microsoft.AspNetCore.Identity;
using SME_Portal.Interfaces;
using SME_Portal.Models.Enums;

namespace SME_Portal.Models
{
    public class ApplicationUser : IdentityUser, IHasCreationAudit
    {
        public string FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Gender { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? CreatedBy { get; set; }
        public bool isActive { get; set; } = true;
        public Roles Role { get; set; }
        
    }
}
