using SME_Portal.Models;
using SME_Portal.Models.Enums;
using System.ComponentModel;

namespace SME_Portal.Dtos.Policy
{
    public class AddNewPolicyConfirmationDto
    {
        public int? ClientId {  get; set; }
        public bool HasVatRegister { get; set; }
        public string? VATNumberOrTRN { get; set; }
        public string? offerReference { get; set; }
        public DateTime InceptionDate { get; set; }
        public bool HasCOC { get; set; }
        public string clientName { get; set; }
        public ClientType clientType { get; set; }
        public string TradeLicenceNumber { get; set; }
        public DateTime TradeLicenceExpire { get; set; }
        public Emirate Emirate { get; set; }
        /*
        public IFormFile CensusFile {  get; set; }
        public IFormFile ConfirmedQuote  {  get; set; }
        public IFormFile TradelicenceCopy {  get; set; }
        public IFormFile VATCertificate {  get; set; }
        public IFormFile COC {  get; set; } //Certificate of Continuity 

        */
        public bool isNewClient {  get; set; }
        public string QuotedCategories { get;set; }



    }
}
