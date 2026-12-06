using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using SME_Portal.Data;
using SME_Portal.Dtos.Messages;
using SME_Portal.Dtos.Policy;
using SME_Portal.Interfaces;

namespace SME_Portal.Services
{
    public class MessageServices : IMessageServices
    {
        private readonly ApplicationDbContext _context;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMemoryCache _cache;

        public MessageServices(ApplicationDbContext context, IUnitOfWork unitOfWork, IMemoryCache cache)
        {
            _context = context;
            _unitOfWork = unitOfWork;
            _cache = cache;
        }
        public async Task<SendMessageResponse> SendMessage(SendMessageDtol sendMessage)
        {
            var response = new SendMessageResponse();
            int count = 0;
            var policy = _context.Policies.FirstOrDefault(o => o.Id == sendMessage.PolicyId);
            if (policy == null)
            {
                response.Message = "Not Found Policy";
                return response;
            }
            var userId = await _unitOfWork.UserResolverService.GetUserId();
            if (userId == string.Empty)
            {
                response.Message = "Must Login";
                return response;
            }

            byte[]? fileBytes = null;

            if (sendMessage.AttachFile is { Length: > 0 })
            {
                using var ms = new MemoryStream();
                await sendMessage.AttachFile.CopyToAsync(ms);
                fileBytes = ms.ToArray();
            }
            _context.MessagesOfPolices.Add(new Models.MessagesOfPolices
            {
                PolicyId = policy.Id,
                userId = userId,
                Message = sendMessage.Message,
                isErrorCorrectionMessage = sendMessage.isErrorCorrectionMessage,
                CreatedAt = DateTime.Now,
                CreatedBy = userId,

                FileName = sendMessage.AttachFile?.FileName,
                ContentType = sendMessage.AttachFile?.ContentType,
                Size = sendMessage.AttachFile?.Length,
                Data = fileBytes

            });

            count = _context.SaveChanges();
            if (count <= 0)
            {
                response.Message = "Error in Add Message";
            }

            return response;

        }

        public async Task<AttachFileResponse> GetAttachFile(int MessageId)
        {
            return await _context.MessagesOfPolices
           .AsNoTracking()
           .Where(o => o.Id == MessageId)
           .Select(o => new AttachFileResponse
           {
               FileName = o.FileName,
               ContentType = o.ContentType,
               Data = o.Data
           })
           .FirstOrDefaultAsync();
        }
    }
}
