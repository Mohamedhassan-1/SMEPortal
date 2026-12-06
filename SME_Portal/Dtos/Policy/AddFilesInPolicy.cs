namespace SME_Portal.Dtos.Policy
{
    public class AddFilesInPolicy
    {
        public int policyId {  get; set; }
        public IFormFile CensusFile { get; set; }
        public IFormFile ConfirmedQuote  {  get; set; }
        public IFormFile TradelicenceCopy {  get; set; }
        public IFormFile VATCertificate {  get; set; }
        public IFormFile? COC {  get; set; } //Certificate of Continuity 
    }
}
