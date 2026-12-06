using SME_Portal.Models.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace SME_Portal.Models
{
    public class EmailVerificationCode
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        [ForeignKey("UserId")]
        public ApplicationUser User { get; set; }
        public string CodeHash { get; set; } = null!;
        public DateTime ExpiresAt { get; set; }
        public int FailedAttempts { get; set; }
        public bool IsUsed { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public CodePurpose Purpose { get; set; }
    }
}
