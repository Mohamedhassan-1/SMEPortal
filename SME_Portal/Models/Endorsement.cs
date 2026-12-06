using SME_Portal.Interfaces;
using SME_Portal.Models.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace SME_Portal.Models
{
    public class Endorsement : IAuditable
    {
        public int Id { get; set; }
        public int PolicyId { get; set; }
        [ForeignKey("PolicyId")]
        public Policy policy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public EndorsementType EndorsementType { get; set; }
        public EndrosmentStatus Status { get; set; }

        public string? AssignedToUserId { get; set; }
        [ForeignKey("AssignedToUserId")]
        public ApplicationUser? AssignedUser { get; set; }
    }
}
