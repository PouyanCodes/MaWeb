
using MediatR;
using Microsoft.AspNetCore.Mvc;
using MaWeb.Application.DTOs.Identity;
using Microsoft.AspNetCore.Authorization;
using MaWeb.Application.Features.Identity.Requests.Queries;

namespace MaWeb.API.Controllers
{
    [ApiController]
    [Route("api/roles")]
    public class RoleController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RoleController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<RoleDTO>> GetRoleById(int id)
        {
            var role = await _mediator.Send(new GetRoleByIdRequest { Id = id });
            return Ok(role);
        }


        [HttpGet("~/api/users/{userId}/roles")]
        public async Task<ActionResult<int>> GetRoleByUserId(int userId)
        {
            var role = await _mediator.Send(new GetRoleByUserIdRequest { UserId = userId });
            return Ok(role);
        }


        [HttpGet("{roleId}/permissions/{permissionId}")]
        public async Task<ActionResult<bool>> CheckPermission(int roleId, int permissionId)
        {
            var response = await _mediator.Send(new CheckPermissionRequest { RoleId = roleId, PermissionId = permissionId });
            return Ok(response);
        }
    }
}
