
using MediatR;
using MaWeb.API.Utility;
using Microsoft.AspNetCore.Mvc;
using MaWeb.Application.DTOs.Identity;
using Microsoft.AspNetCore.Authorization;
using MaWeb.Application.Features.Identity.Requests.Queries;

namespace MaWeb.API.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UserController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UserController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [Authorize]
        [CheckPermission(1)]
        [HttpGet("{id}")]
        public async Task<ActionResult<UserDTO>> GetUserById(int id)
        {
            var user = await _mediator.Send(new GetUserByIdRequest { Id = id });
            return Ok(user);
        }


        [HttpGet("phone/{phoneNumber}")]
        public async Task<ActionResult<UserDTO>> GetUserByPhoneNumber(string phoneNumber)
        {
            var user = await _mediator.Send(new GetUserByPhoneNumberRequest { PhoneNumber = phoneNumber });
            return Ok(user);
        }


        [Authorize]
        [CheckPermission(1)]
        [HttpGet("exists/{id}")]
        public async Task<ActionResult<bool>> ExistsById(int id)
        {
            var response = await _mediator.Send(new UserExistsByIdRequest { Id = id });
            return Ok(response);
        }


        [HttpGet("exists/phone/{phoneNumber}")]
        public async Task<ActionResult<bool>> ExistsByPhoneNumber(string phoneNumber)
        {
            var response = await _mediator.Send(new UserExistsByPhoneNumberRequest { PhoneNumber = phoneNumber });
            return Ok(response);
        }
    }
}
