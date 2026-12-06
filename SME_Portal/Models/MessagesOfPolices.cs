using SME_Portal.Interfaces;
using System.ComponentModel.DataAnnotations.Schema;

namespace SME_Portal.Models
{
    public class MessagesOfPolices : IAuditable
    {
        public int Id { get; set; }
        public int PolicyId { get; set; }
        [ForeignKey("PolicyId")]
        public Policy policy { get; set; }

        public string userId { get; set; }
        [ForeignKey("userId")]
        public ApplicationUser ApplicationUser { get; set; }
        public string Message { get; set; }
        public bool isErrorCorrectionMessage { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }

        public string? FileName { get; set; }
        public string? ContentType { get; set; }
        public long? Size { get; set; }
        public byte[]? Data { get; set; } = Array.Empty<byte>();
    }
}
