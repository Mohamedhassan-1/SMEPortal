using SME_Portal.Dtos.Messages;

namespace SME_Portal.Interfaces
{
    public interface IMessageServices
    {
        Task<SendMessageResponse> SendMessage(SendMessageDtol sendMessage);
        Task<AttachFileResponse> GetAttachFile(int MessageId);
    }
}
