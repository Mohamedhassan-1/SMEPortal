using SME_Portal.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace SME_Portal.Dtos.Messages
{
    public class MessageDetails
    {
       public string UserName { get; set; }
       public DateTime? CreatedAt { get; set; }
       public string Message { get; set; }
       public bool isErrorCorrectionMessage { get; set; }
       public string? FileName { get; set; }
       public int MessageId { get; set; }
    }
}
