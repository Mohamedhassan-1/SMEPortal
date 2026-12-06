namespace SME_Portal.Dtos.Messages
{
    public class AttachFileResponse
    {
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = "application/octet-stream";
        public byte[] Data { get; set; } = Array.Empty<byte>();
    }
}
