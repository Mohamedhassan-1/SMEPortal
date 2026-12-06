using SME_Portal.Interfaces;
using SME_Portal.Models.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace SME_Portal.Models
{
    public class PolicyFiles : IAuditable
    {
        public int Id { get; set; }
        public int PolicyId { get; set; }
        [ForeignKey("PolicyId")]
        public Policy policy { get; set; }

        public string FileName { get; set; }
        public string ContentType { get; set; }
        public long Size { get; set; }
        public byte[] Data { get; set; } = Array.Empty<byte>();

        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public TypeOfFile type {  get; set; }
    }
}
