using System.ComponentModel.DataAnnotations.Schema;

namespace SME_Portal.Dtos.Census
{
    public class DataOfCensus
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public DateTime DOB { get; set; }
        public string Geneder { get; set; }
        public string Relation { get; set; }
        public string MaritalStatus { get; set; }
        public string Nationality { get; set; }
        public string EmirateOfVisa { get; set; }
        public string EmiratesID { get; set; }
        public string PassportNO { get; set; }
        public string VisaFileNo { get; set; }
        public string Category { get; set; }
        public DateTime EffectiveDate { get; set; }
        public string PrincipalEmiratesID { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
    }
}
