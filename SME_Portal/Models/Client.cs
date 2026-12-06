using SME_Portal.Interfaces;
using SME_Portal.Models.Enums;
using System.ComponentModel;

namespace SME_Portal.Models
{
    public class Client : IAuditable
    {
        public int Id { get; set; }
        public string clientName { get; set; }
        public ClientType clientType { get; set; }
        public string TradeLicenceNumber { get; set; }
        public DateTime TradeLicenceExpire { get; set; }
        public Emirate Emirate { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }

        public bool HasVatRegister { get; set; }
        public string? VATNumberOrTRN { get; set; }
    }
}
