using Helpdesk.Base.Domain.ExceptionHandling;
using Helpdesk.ExceptionHandling.Contract;
using Helpdesk.ExceptionHandling.Contract.ResultPattern;
using Helpdesk.IdentityAccount.Domain;
using Helpdesk.Permission.Contracts;
using Helpdesk.Permission.Contracts.DTOs;
using Microsoft.AspNetCore.Identity;

namespace Helpdesk.Permission;

public class PermissionAppService : IPermissionAppService, IPermissionChecker

{
    private readonly PermissionManager permissionManager;
    private readonly UserManager<ApplicationUser> userManager;
    private readonly RoleManager<IdentityRole> roleManager;

    public PermissionAppService(
        PermissionManager permissionManager,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        this.permissionManager = permissionManager;
        this.userManager = userManager;
        this.roleManager = roleManager;
    }

    public async Task<Result> UpdatePermissionGrants(PermissionGrantUpdateDto permissionGrants, Guid providerId)
    {
        if (!await CheckIfProviderIdExistAsync(providerId))
            return ResultFactory.FailureSimple(GeneralErrorCodes.InvalidRequest);

        var result = await permissionManager.UpdatePermissionGrants(permissionGrants, providerId);

        return result;
    }

    public async Task<Result<PermissionsRequestResponseDto>> CreatePermissionsRequestResponseDtoAsync(Guid providerId)
    {
        if (!await CheckIfProviderIdExistAsync(providerId))
            return ResultFactory.FailureSimple<PermissionsRequestResponseDto>(GeneralErrorCodes.InvalidRequest);

        var dto = await permissionManager.CreatePermissionsRequestResponseDtoAsync(providerId);

        return ResultFactory.Success(dto);
    }

    public async Task<bool> HasUserPermissionAsync(Guid userId, string permissionName)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return false;

        bool userHasPermission = await permissionManager.HasPermissionAsync(userId, permissionName);

        if (userHasPermission)
            return true;


        var userRoles = await userManager.GetRolesAsync(user);

        if (userRoles is not null && userRoles.Count > 0)
        {
            foreach (var userRole in userRoles)
            {
                IdentityRole? role = await roleManager.FindByNameAsync(userRole);

                if (role is not null)
                {
                    bool roleHasPermission = await permissionManager.HasPermissionAsync(Guid.Parse(role.Id), permissionName);

                    if (roleHasPermission)
                        return true;
                }
            }
        }

        return false;
    }

    private async Task<bool> CheckIfProviderIdExistAsync(Guid providerId)
    {
        if (providerId == Guid.Empty)
            return false;

        var user = await userManager.FindByIdAsync(providerId.ToString());
        if (user is null)
        {
            var role = await roleManager.FindByIdAsync(providerId.ToString());
            if (role is null)
                return false;
        }

        return true;
    }
}