namespace SME_Portal.Dtos.Endorsement
{
    public class RemoveEndorsementDto
    {
        public string PolicyCode { get; set; }
        public IFormFile file { get; set; }
    }
}
