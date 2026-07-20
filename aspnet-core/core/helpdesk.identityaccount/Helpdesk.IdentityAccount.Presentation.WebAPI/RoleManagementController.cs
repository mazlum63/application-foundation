using Helpdesk.Base.Domain.ExceptionHandling;
using Helpdesk.ExceptionHandling.Contract.ResultPattern;
using Helpdesk.IdentityAccount.Application.RoleManagement;
using Helpdesk.IdentityAccount.Application.RoleManagement.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Helpdesk.IdentityAccount.Presentation.WebAPI
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleManagementController(IRoleApptService roleManager) : ControllerBase
    {
        [Authorize("RoleCreate")]
        [HttpPost("CreateRole")]
        public async Task<IActionResult> CreateRoleAsync(string roleName)
        {
            var result = await roleManager.CreateRoleAsync(roleName);

            return result.ToIActionResult();
        }

        [Authorize("RoleRead")]
        [HttpGet("GetRoles")]
        public async Task<ActionResult<Result<List<RoleDto>>>> GetRolesAsync()
        {
            var result = await roleManager.GetRolesAsync();

            return result.ToActionResult();
        }

        [Authorize("RoleRead")]
        [HttpGet("GetRole")]
        public async Task<ActionResult<Result<RoleDto>>> GetRoleAsync(Guid roleId)
        {
            var result = await roleManager.GetRoleAsync(roleId);

            return result.ToActionResult();
        }

        [Authorize("RoleEdit")]
        [HttpPut("ChangeRoleName")]
        public async Task<IActionResult> ChangeRoleNameAsync(RoleDto input)
        {
            var result = await roleManager.ChangeRoleNameAsync(input);

            return result.ToIActionResult();
        }

        [Authorize("RoleDelete")]
        [HttpDelete("DeleteRole")]
        public async Task<IActionResult> DeleteRoleAsync(Guid roleId)
        {
            var result = await roleManager.DeleteRoleAsync(roleId);

            return result.ToIActionResult();
        }
    }
}
