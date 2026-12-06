using SME_Portal.Dtos.Census;
using SME_Portal.Models.Enums;

namespace SME_Portal.Dtos.Endorsement
{
    public class EndorsementRequestsDto
    {
        public int EndrosmentId { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }
        public EndorsementType EndorsementType { get; set; }

        //public List<DataOfCensus> dataOfCensus { get; set; }
        public EndrosmentStatus Status { get; set; }
        public string ClientName { get; set; }
        public string PolicyCode { get; set; }
    }
}
