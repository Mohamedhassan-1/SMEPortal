using SME_Portal.Interfaces;
using SME_Portal.Models.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace SME_Portal.Models
{
    public class Policy : IAuditable
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public int ClientId { get; set; }
        [ForeignKey("ClientId")]
        public Client client { get; set; }
       
        public string? offerReference { get; set; }
        public DateTime InceptionDate { get; set; }
        public bool HasCOC { get; set; }
        public PolicyStatus Status { get; set; }
        public string JsonCode {  get; set; }

        public List<QuotedCategories> Categories { get; set; }
        public List<PolicyFiles> files { get; set; }

        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }

        public DateTime? Submitted { get; set; }
        public string BrokerName { get; set; }

        public List<MessagesOfPolices> Messages { get; set; }

        public string? AssignedToUserId { get; set; }
        [ForeignKey("AssignedToUserId")]
        public ApplicationUser? AssignedUser { get; set; }

    }
}
