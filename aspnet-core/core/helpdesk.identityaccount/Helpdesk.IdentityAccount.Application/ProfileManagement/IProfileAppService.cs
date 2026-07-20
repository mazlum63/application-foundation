using Helpdesk.Base.Domain.ExceptionHandling;
using Helpdesk.IdentityAccount.Application.UserManagement.DTOs;

namespace Helpdesk.IdentityAccount.Application.ProfileManagement;

public interface IProfileAppService
{
    Task<Result<ApplicationUserDto>> GetMyProfileAsync();
    Task<Result> EditProfileAsync(EditProfileDto input);
    Task<Result> ChangeEmailAsync(string email);
    Task<Result> ConfirmEmailChangeAsync(ConfirmEmailChangeDto input);
    Task<Result> ChangePasswordAsync(ChangePasswordDto input);
    Task<Result> DeleteUserAsync(string password);
}