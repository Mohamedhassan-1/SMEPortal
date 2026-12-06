using SME_Portal.Models.Enums;

namespace SME_Portal.Dtos.Clients
{
    public class GetAllClientsResponse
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
