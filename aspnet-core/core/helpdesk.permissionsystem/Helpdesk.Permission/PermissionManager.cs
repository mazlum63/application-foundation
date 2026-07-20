using Helpdesk.Base.Domain.ExceptionHandling;
using Helpdesk.Base.Domain.Repositories.Interfaces;
using Helpdesk.ExceptionHandling.Contract.Exceptions;
using Helpdesk.ExceptionHandling.Contract.ResultPattern;
using Helpdesk.Permission.Contracts.DTOs;
using Helpdesk.Permission.Contracts.Entities;

namespace Helpdesk.Permission;

public class PermissionManager
{
    private readonly IRepository<PermissionEntity, Guid> permissionRepository;
    private readonly IRepository<PermissionGroup, Guid> permissionGroupRepository;
    private readonly IRepository<PermissionGrant, Guid> permissionGrantRepository;

    public PermissionManager(
        IRepository<PermissionEntity, Guid> permissionRepository,
        IRepository<PermissionGroup, Guid> permissionGroupRepository,
        IRepository<PermissionGrant, Guid> permissionGrantRepository)
    {
        this.permissionRepository = permissionRepository;
        this.permissionGroupRepository = permissionGroupRepository;
        this.permissionGrantRepository = permissionGrantRepository;
    }
    public async Task CreateGroupAsync(string name, string displayname)
    {
        PermissionGroup? group = await permissionGroupRepository.FindAsync(g => g.Name == name);
        if (group is not null)
            return;

        PermissionGroup newGroup = new()
        {
            Id = Guid.NewGuid(),
            Name = name,
            DisplayName = displayname,
        };

        _ = await permissionGroupRepository.InsertAsync(newGroup, true);
    }

    public async Task CreatePermissionAsync(string groupName, string name, string displayName)
    {
        PermissionEntity? permission = await permissionRepository.FindAsync(p => p.Name == name);

        if (permission is not null)
            return;

        PermissionEntity newPermission = new()
        {
            Id = Guid.NewGuid(),
            Name = name,
            DisplayName = displayName,
            GroupName = groupName,
        };

        _ = await permissionRepository.InsertAsync(newPermission, true) ??
            throw new DomainException(message: $"Permission with name {newPermission.Name} did not create.");
    }

    public async Task<Result> UpdatePermissionGrants(PermissionGrantUpdateDto permissionGrants, Guid providerId)
    {
        if (permissionGrants is null || permissionGrants.Permissions.Count is 0)
            return ResultFactory.Failure();
        //return ResultFactory.Failure();

        foreach (var permissionGrant in permissionGrants.Permissions)
        {
            var isExists = await permissionRepository.AnyAsync(p => p.Name == permissionGrant.Name);
            if (!isExists)
                return ResultFactory.Failure();

            PermissionGrant? grant = await permissionGrantRepository.FindAsync(pg => pg.Name == permissionGrant.Name && pg.ProviderId == providerId);

            if (permissionGrant.IsGranted && grant is null)
            {
                PermissionGrant newGrant = new()
                {
                    Id = Guid.NewGuid(),
                    Name = permissionGrant.Name,
                    ProviderId = providerId
                };
                await permissionGrantRepository.InsertAsync(newGrant);
            }

            if (!permissionGrant.IsGranted && grant is not null)
                await permissionGrantRepository.DeleteAsync(pg => pg.Id == grant.Id);
        }

        await permissionGrantRepository.SaveChangesAsync();


        return ResultFactory.Success();
    }

    public async Task<PermissionsRequestResponseDto> CreatePermissionsRequestResponseDtoAsync(Guid providerId)
    {
        PermissionsRequestResponseDto permissionsRequestResponseDto = new() { PermissionGroups = [] };
        List<PermissionGroup> permissionGroups = await permissionGroupRepository.GetListAsync();

        if (permissionGroups is not null)
        {
            foreach (var permissionGroup in permissionGroups)
            {
                ResponsePermissionGroup group = new() { Name = permissionGroup.Name, DisplayName = permissionGroup.DisplayName, Permissions = [] };

                List<PermissionEntity>? groupPermissions = await permissionRepository.GetListAsync(x => x.GroupName == permissionGroup.Name);

                if (groupPermissions.Count > 0)
                {
                    foreach (var permission in groupPermissions)
                    {
                        bool isGranted = await HasPermissionAsync(providerId, permission.Name);
                        ResponsePermission per = new()
                        {
                            Name = permission.Name,
                            DisplayName = permission.DisplayName,
                            IsGranted = isGranted
                        };
                        group.Permissions.Add(per);
                    }
                    permissionsRequestResponseDto.PermissionGroups.Add(group);
                }
            }
        }

        return permissionsRequestResponseDto;
    }

    public async Task<bool> HasPermissionAsync(Guid providerId, string permissionName)
    {
        PermissionGrant? permissionGrant = await permissionGrantRepository.FindAsync(grants => grants.ProviderId == providerId && grants.Name == permissionName);

        return permissionGrant is not null;
    }
}