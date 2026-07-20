using Helpdesk.Base.Application.DTOs;
using Helpdesk.Base.Domain.ExceptionHandling;
using Helpdesk.ExceptionHandling.Contract.ResultPattern;
using Helpdesk.IdentityAccount.Application.AdminManagement.DTOs;
using Helpdesk.IdentityAccount.Application.UserManagement;
using Helpdesk.IdentityAccount.Application.UserManagement.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Helpdesk.IdentityAccount.Presentation.WebAPI
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserManagementController(IUserAppService userManager) : ControllerBase
    {
        [Authorize("UserCreate")]
        [HttpPost("CreateUser")]
        public async Task<IActionResult> CreateUserAsync(UserCreateEditDto input)
        {
            var result = await userManager.CreateAsync(input);

            return result.ToIActionResult();
        }

        [Authorize("UserRead")]
        [HttpGet("GetUsers")]
        public async Task<ActionResult<Result<PagedResultDto<ApplicationUserDto>>>> GetUsersAsync([FromQuery] PagedResultRequestDto input, string? searchTerm)
        {
            var result = await userManager.GetUsersAsync(input, searchTerm);

            return result.ToActionResult();
        }

        [Authorize("UserRead")]
        [HttpGet("GetUser")]
        public async Task<ActionResult<Result<ApplicationUserDto>>> GetUserAsync(Guid userId)
        {
            var result = await userManager.GetUserAsync(userId);

            return result.ToActionResult();
        }

        [Authorize("UserEdit")]
        [HttpPut("ChangeUser")]
        public async Task<IActionResult> ChangeUserAsync(Guid userId, UserCreateEditDto input)
        {
            var result = await userManager.ChangeUserAsync(userId, input);

            return result.ToIActionResult();
        }

        [Authorize("UserDelete")]
        [HttpDelete("DeleteUser")]
        public async Task<IActionResult> DeleteUserAsync(Guid userId)
        {
            var result = await userManager.DeleteUserAsync(userId);

            return result.ToIActionResult();
        }
    }
}