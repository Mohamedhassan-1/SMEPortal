using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SME_Portal.Dtos.Messages;
using SME_Portal.Dtos.Policy;
using SME_Portal.Filters;
using SME_Portal.Interfaces;

namespace SME_Portal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UnderWriterController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        public UnderWriterController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

       
    }
}
