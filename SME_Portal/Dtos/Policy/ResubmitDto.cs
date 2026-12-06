using SME_Portal.Models.Enums;

namespace SME_Portal.Dtos.Policy
{
    public class ResubmitDto
    {
        public int policyId { get; set; }
        public string clientName { get; set; }
        public ClientType clientType { get; set; }
        public Emirate emirate { get; set; }
        public bool hasCOC { get; set; }
        public bool hasVatRegister { get; set; }
        public DateTime inceptionDate { get; set; }
        public string offerReference { get; set; }
        public string quotedCategories { get; set; }
        public DateTime tradeLicenceExpire { get; set; }
        public string tradeLicenceNumber { get; set; }
        public string vatNumberOrTRN { get; set; }


        public IFormFile CensusFile { get; set; }
        public IFormFile ConfirmedQuote { get; set; }
        public IFormFile TradelicenceCopy { get; set; }
        public IFormFile VATCertificate { get; set; }
        public IFormFile? COC { get; set; } //Certificate of Continuity 
    }
}
