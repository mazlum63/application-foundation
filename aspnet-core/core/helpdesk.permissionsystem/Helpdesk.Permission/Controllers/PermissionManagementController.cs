using Helpdesk.Base.Domain.ExceptionHandling;
using Helpdesk.ExceptionHandling.Contract.ResultPattern;
using Helpdesk.Permission.Contracts;
using Helpdesk.Permission.Contracts.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Helpdesk.Permission.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PermissionManagementController(IPermissionAppService permissionManagement) : ControllerBase
    {
        [Authorize]
        [HttpGet("GetPermissions")]
        public async Task<ActionResult<Result<PermissionsRequestResponseDto>>> GetPermissionsAsync(Guid providerId)
        {
            var result = await permissionManagement.CreatePermissionsRequestResponseDtoAsync(providerId);

            return result.ToActionResult();
        }

        [Authorize]
        [HttpPut("ChangePermissions")]
        public async Task<IActionResult> ChangePermissionsAsync(PermissionGrantUpdateDto permissionGrants, Guid providerId)
        {
            var result = await permissionManagement.UpdatePermissionGrants(permissionGrants, providerId);
            return result.ToIActionResult();
        }
    }
}