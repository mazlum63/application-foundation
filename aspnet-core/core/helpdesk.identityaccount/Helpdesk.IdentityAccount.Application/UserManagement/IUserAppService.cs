using Helpdesk.Base.Application.DTOs;
using Helpdesk.Base.Domain.ExceptionHandling;
using Helpdesk.IdentityAccount.Application.AdminManagement.DTOs;
using Helpdesk.IdentityAccount.Application.UserManagement.DTOs;

namespace Helpdesk.IdentityAccount.Application.UserManagement;

public interface IUserAppService
{
    Task<Result<PagedResultDto<ApplicationUserDto>>> GetUsersAsync(PagedResultRequestDto input, string? searchTerm);
    Task<Result<ApplicationUserDto>> GetUserAsync(Guid userId);
    Task<Result<IList<string>>> GetUserRolesAsync(Guid userId);
    Task<Result> CreateAsync(UserCreateEditDto input);
    Task<Result> ChangeUserAsync(Guid userId, UserCreateEditDto input);
    Task<Result> DeleteUserAsync(Guid userId);
}