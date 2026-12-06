using SME_Portal.Models;
using SME_Portal.Models.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace SME_Portal.Dtos.Endorsement
{
    public class ResubmitEndroDto
    {
        public int EndrosmentId { get; set; }
        public EndorsementType EndorsementType { get; set; }
        public IFormFile CensusFile {  get; set; }
    }
}
