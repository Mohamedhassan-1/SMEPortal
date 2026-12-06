using SME_Portal.Interfaces;

namespace SME_Portal.Models
{
    public class QuotedCategories : IAuditable
    {
        public int Id {  get; set; }
        public int PolicyId {  get; set; }
        public Policy Policy {  get; set; }
        public string Category { get; set; }

        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }

    }
}
