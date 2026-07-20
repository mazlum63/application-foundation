using Helpdesk.Base.Domain.ExceptionHandling;
using Helpdesk.Base.Domain.Repositories.Interfaces;
using Helpdesk.ExceptionHandling.Contract;
using Helpdesk.ExceptionHandling.Contract.ResultPattern;
using Helpdesk.IdentityAccount.Application.RoleManagement.DTOs;
using Helpdesk.IdentityAccount.Domain.RoleManagement;
using Helpdesk.Permission.Contracts.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.IdentityAccount.Application.RoleManagement;

public class RoleAppService : IRoleApptService
{
    private readonly RoleManager<IdentityRole> roleManager;
    private readonly IRepository<PermissionGrant, Guid> permissionGrantRepository;
    public RoleAppService(RoleManager<IdentityRole> roleManager, IRepository<PermissionGrant, Guid> permissionGrantRepository)
    {
        this.roleManager = roleManager;
        this.permissionGrantRepository = permissionGrantRepository;
    }

    public async Task<Result> CreateRoleAsync(string roleName)
    {
        var role = await roleManager.FindByNameAsync(roleName);

        if (role is not null)
            return ResultFactory.FailureSimple(RoleErrorCodes.RoleAlreadyExists);

        var result = await roleManager.CreateAsync(new IdentityRole { Name = roleName });

        if (!result.Succeeded)
            return ResultFactory.FailureSimple(GeneralErrorCodes.InvalidRequest);

        return ResultFactory.SuccessSimple(RoleInfoCodes.RoleCreated);
    }
    public async Task<Result<List<RoleDto>>> GetRolesAsync()
    {
        List<IdentityRole> roles = await roleManager.Roles.ToListAsync();

        if (roles.Count <= 0)
            return ResultFactory.FailureSimple<List<RoleDto>>(RoleErrorCodes.RolesNotExists);

        return ResultFactory.Success(roles.MapToDto());
    }

    public async Task<Result<RoleDto>> GetRoleAsync(Guid roleId)
    {
        IdentityRole? role = await roleManager.FindByIdAsync(roleId.ToString());

        if (role is null)
            return ResultFactory.FailureSimple<RoleDto>(RoleErrorCodes.RoleNotExists);

        return ResultFactory.Success(role.MapToDto());
    }

    public async Task<Result<RoleDto>> GetRoleByNameAsync(string roleName)
    {
        var role = await roleManager.FindByNameAsync(roleName);

        if (role is null)
            return ResultFactory.FailureSimple<RoleDto>(RoleErrorCodes.RoleNotExists);

        return ResultFactory.Success(role.MapToDto());
    }

    public async Task<Result> ChangeRoleNameAsync(RoleDto input)
    {
        var role = await roleManager.FindByIdAsync(input.Id.ToString());

        if (role is null)
            return ResultFactory.FailureSimple<RoleDto>(RoleErrorCodes.RoleNotExists);

        var result = await CheckIfRoleNameExistsAsync(input.Name!);
        if (result.IsFailure)
            return result;

        await roleManager.SetRoleNameAsync(role, input.Name);

        var identityResult = await roleManager.UpdateAsync(role);

        if (!identityResult.Succeeded)
            return ResultFactory.FailureSimple(GeneralErrorCodes.InvalidRequest);

        return ResultFactory.SuccessSimple(RoleInfoCodes.RoleUpdated);
    }

    public async Task<Result> DeleteRoleAsync(Guid roleId)
    {
        var role = await roleManager.FindByIdAsync(roleId.ToString());

        if (role is null)
            return ResultFactory.FailureSimple<RoleDto>(RoleErrorCodes.RoleNotExists);

        var result = await roleManager.DeleteAsync(role);

        if (!result.Succeeded)
            return ResultFactory.FailureSimple(GeneralErrorCodes.InvalidRequest);

        return await DeleteRolePermissionGrantsAsync(roleId);
    }

    private async Task<Result> CheckIfRoleNameExistsAsync(string roleName)
    {
        var isNewRoleExist = await roleManager.FindByNameAsync(roleName);

        if (isNewRoleExist is not null)
            return ResultFactory.FailureSimple(RoleErrorCodes.RoleAlreadyExists);

        return ResultFactory.Success();
    }

    private async Task<Result> DeleteRolePermissionGrantsAsync(Guid roleId)
    {
        List<PermissionGrant>? permissionGrants = await permissionGrantRepository.GetListAsync(p => p.ProviderId == roleId);

        if (permissionGrants is not null)
        {
            foreach (var permissionGrant in permissionGrants)
                await permissionGrantRepository.DeleteAsync(pg => pg.Id == permissionGrant.Id);
        }
        await permissionGrantRepository.SaveChangesAsync();

        return ResultFactory.SuccessSimple(RoleInfoCodes.RoleDeleted);
    }
}