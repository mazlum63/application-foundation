using Helpdesk.Base.Domain.ExceptionHandling;
using Helpdesk.ExceptionHandling.Contract.ResultPattern;
using Helpdesk.IdentityAccount.Application.ProfileManagement;
using Helpdesk.IdentityAccount.Application.UserManagement.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Helpdesk.IdentityAccount.Presentation.WebAPI
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProfileController(IProfileAppService profileAppService, IAuthenticatorAppService authenticatorAppService) : ControllerBase
    {
        [HttpGet("GetMyProfile")]
        public async Task<ActionResult<Result<ApplicationUserDto>>> GetMyProfileAsync()
        {
            var result = await profileAppService.GetMyProfileAsync();

            return result.ToActionResult();
        }

        [HttpPut("EditProfile")]
        public async Task<IActionResult> EditProfileAsync(EditProfileDto input)
        {
            var result = await profileAppService.EditProfileAsync(input);

            return result.ToIActionResult();
        }

        [HttpPut("ChangeEmail")]
        public async Task<IActionResult> ChangeEmailAsync(string email)
        {
            var result = await profileAppService.ChangeEmailAsync(email);

            return result.ToIActionResult();
        }

        [AllowAnonymous]
        [HttpPut("ConfirmEmailChange")]
        public async Task<IActionResult> ConfirmEmailChangeAsync(ConfirmEmailChangeDto input)
        {
            var result = await profileAppService.ConfirmEmailChangeAsync(input);

            return result.ToIActionResult();
        }

        [HttpPut("ChangePassword")]
        public async Task<IActionResult> ChangePasswordAsync(ChangePasswordDto input)
        {
            var result = await profileAppService.ChangePasswordAsync(input);

            return result.ToIActionResult();
        }

        [HttpDelete("DeleteUser")]
        public async Task<IActionResult> DeleteUserAsync(string password)
        {
            var result = await profileAppService.DeleteUserAsync(password);

            return result.ToIActionResult();
        }

        [HttpGet("CreateAuthenticatorKey")]
        public async Task<ActionResult<Result<string>>> CreateAuthenticatorKeyAsync()
        {
            var result = await authenticatorAppService.GenerateAuthenticatorKeyAsync();

            return result.ToActionResult();
        }

        [HttpGet("ResetAuthenticatorKey")]
        public async Task<IActionResult> ResetAuthenticatorKeyAsync()
        {
            var result = await authenticatorAppService.ResetAuthenticatorKeyAsync();

            return result.ToIActionResult();
        }

        [HttpGet("GetAuthenticatorKey")]
        public async Task<ActionResult<Result<string>>> GetAuthenticatorKeyAsync()
        {
            var result = await authenticatorAppService.GetAuthenticatorKeyAsync();

            return result.ToActionResult();
        }

        [HttpGet("ResetRecoveryCodes")]
        public async Task<ActionResult<Result<IEnumerable<string>>>> ResetRecoveryCodesAsync()
        {
            var result = await authenticatorAppService.ResetRecoveryCodesAsync();

            return result.ToActionResult();
        }

        [HttpGet("GetRecoveryCodesCount")]
        public async Task<ActionResult<Result<int>>> GetRecoveryCodesCountAsync()
        {
            var result = await authenticatorAppService.GetRecoveryCodesCountAsync();

            return result.ToActionResult();
        }

        [HttpPut("EnableAuthenticator")]
        public async Task<ActionResult<Result<IEnumerable<string>>>> EnableAuthenticatorAsync(string code)
        {
            var result = await authenticatorAppService.EnableAuthenticatorAsync(code);

            return result.ToActionResult();
        }

        [HttpPut("DisableAuthenticator")]
        public async Task<IActionResult> DisableAuthenticatorAsync()
        {
            var result = await authenticatorAppService.DisableAuthenticatorAsync();

            return result.ToIActionResult();
        }
    }
}