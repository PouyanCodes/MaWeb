
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using MaWeb.Application.Contracts.Identity;

namespace MaWeb.API.Utility
{
    public class CheckPermissionAttribute : Attribute, IAsyncAuthorizationFilter
    {
        private readonly int _permissionId;

        public CheckPermissionAttribute(int permissionId)
        {
            _permissionId = permissionId;
        }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            var httpContext = context.HttpContext;

            // Get role Id from token

            var roleIdStr = httpContext.User.FindFirst(ClaimTypes.Role).Value;


            if (!int.TryParse(roleIdStr, out int roleId) || roleIdStr == null)
            {
                context.Result = new ForbidResult();
                return;
            }

            var _authService = httpContext.RequestServices.GetService<IRoleRepository>();

            if (_authService == null)
            {
                context.Result = new StatusCodeResult(500);
                return;
            }

            // Check permission

            var hasPermission = await _authService.CheckPermission(roleId, _permissionId);

            if (!hasPermission)
                context.Result = new ForbidResult();
        }
    }
}
