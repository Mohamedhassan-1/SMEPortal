using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SME_Portal.Dtos.User;
using SME_Portal.Interfaces;

namespace SME_Portal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public ClientController(IUnitOfWork unitOfWork)
        {
            this._unitOfWork = unitOfWork;
        }
        [HttpPost("GetAll")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var result = await _unitOfWork.ClientService.GetAllClients();
            return Ok(result);
        }



    }
}
