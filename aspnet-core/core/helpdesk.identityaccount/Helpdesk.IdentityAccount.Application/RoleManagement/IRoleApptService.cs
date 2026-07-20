using Helpdesk.Base.Domain.ExceptionHandling;
using Helpdesk.IdentityAccount.Application.RoleManagement.DTOs;

namespace Helpdesk.IdentityAccount.Application.RoleManagement;

public interface IRoleApptService
{
    Task<Result> CreateRoleAsync(string roleName);
    Task<Result<List<RoleDto>>> GetRolesAsync();
    Task<Result<RoleDto>> GetRoleAsync(Guid roleId);
    Task<Result<RoleDto>> GetRoleByNameAsync(string roleName);
    Task<Result> ChangeRoleNameAsync(RoleDto input);
    Task<Result> DeleteRoleAsync(Guid roleId);
}