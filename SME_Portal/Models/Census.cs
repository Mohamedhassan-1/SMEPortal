using SME_Portal.Interfaces;
using SME_Portal.Models.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace SME_Portal.Models
{
    public class Census: IAuditable
    {
        public int Id { get; set; }
        public int PolicyId { get; set; }
        [ForeignKey("PolicyId")]
        public Policy Policy { get; set; }
         
        public string FullName { get; set; }
        public DateTime DOB { get; set; }
        public string Geneder { get; set; }
        public string Relation { get; set; }
        public string MaritalStatus { get; set; }
        public string Nationality { get; set; }
        public string EmirateOfVisa { get; set; }
        public string EmiratesID  { get; set; }
        public string PassportNO  { get; set; }
        public string VisaFileNo { get; set; }
        public string Category { get; set; }
        public DateTime EffectiveDate  { get; set; }
        public string PrincipalEmiratesID { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }

        public int? EndorsementId { get; set; }
        [ForeignKey("EndorsementId")]
        public Endorsement? Endorsement { get; set; }
        public bool IsDeleted { get; set; }
        public EndrosmentStatus Status {  get; set; }
    }


}
