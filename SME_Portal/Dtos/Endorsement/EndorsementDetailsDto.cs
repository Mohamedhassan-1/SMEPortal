using SME_Portal.Dtos.Census;
using SME_Portal.Dtos.Messages;
using SME_Portal.Interfaces;
using SME_Portal.Models.Enums;

namespace SME_Portal.Dtos.Endorsement
{
    public class EndorsementDetailsDto : ServiceResponse
    {
        public int EndrosmentId { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }
        public string BrokerName { get; set; }
        public string ClientName { get; set; }
        public EndorsementType EndorsementType { get; set; }

        public List<DataOfCensus> dataOfCensus { get; set; }
        public EndrosmentStatus Status { get; set; }
        public string AssignedUser { get; set; }
        public int PolicyId { get; set; }
        public List<MessageDetails> MessageDetails { get; set; } = new();



        public string Code { get; set; }
        public DateTime? Submitted { get; set; }
        public string ClientType { get; set; }
        public string TradeLicenceNumber { get; set; }
        public DateTime TradeLicenceExpiry { get; set; }
        public string VATregistered { get; set; }
        public string VATNumberOrTRN { get; set; }
        public Emirate Emirate { get; set; }
        public string QuoteOfferReference { get; set; }
        public DateTime InceptionDate { get; set; }
        public string QuotedCategories { get; set; }
        public string COC { get; set; }

        public string? AssiginedToId { get; set; }
    }
}
