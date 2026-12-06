using SME_Portal.Dtos.Census;
using SME_Portal.Dtos.Messages;
using SME_Portal.Models.Enums;
using System;
using System.ComponentModel;

namespace SME_Portal.Dtos.Policy
{
    public class PolicyDetails 
    { 
        public int Id { get; set; }
        public string Code { get; set; }
        public string ClientName { get; set; }
        public string BrokerName { get; set; }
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
        public List<DataOfCensus> dataOfCensus { get; set; } =new List<DataOfCensus>();
        public PolicyStatus Status { get; set; }

        public IFormFile Confirmedquote { get; set; }
        public IFormFile Censuslist  { get; set; }
        public IFormFile TradelicenceCopy { get; set; }
        public IFormFile VATCertificate { get; set; }
        public IFormFile COCFile { get; set; }
        public List<MessageDetails> MessageDetails { get; set; } = new();

        public int? ConfirmedquoteId { get; set; }
        public int? CensuslistId { get; set; }
        public int? TradelicenceCopyId { get; set; }
        public int? VATCertificateId { get; set; }
        public int? COCFileId { get; set; }
        public string? AssiginedTo { get; set; }
        public string? AssiginedToId { get; set; }
    }
}
