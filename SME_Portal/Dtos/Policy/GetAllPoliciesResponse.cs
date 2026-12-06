using SME_Portal.Models;
using SME_Portal.Models.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace SME_Portal.Dtos.Policy
{
    public class GetAllPoliciesResponse
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string ClientName { get; set; }
        public string BrokerName { get; set; }
        public PolicyStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? Submitted { get; set; }

    }
}
