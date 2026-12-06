namespace SME_Portal.Dtos.Messages
{
    public class SendMessageDtol
    {
        public int PolicyId { get; set; }
        public string Message { get; set; }
        public bool isErrorCorrectionMessage { get; set; }
        public IFormFile? AttachFile { get; set; }
    }
}
