using Helpdesk.Base.Domain.ExceptionHandling;
using Helpdesk.Permission.Contracts.DTOs;

namespace Helpdesk.Permission.Contracts;

public interface IPermissionAppService
{
    Task<Result> UpdatePermissionGrants(PermissionGrantUpdateDto permissionGrants, Guid providerId);
    Task<Result<PermissionsRequestResponseDto>> CreatePermissionsRequestResponseDtoAsync(Guid providerId);
}