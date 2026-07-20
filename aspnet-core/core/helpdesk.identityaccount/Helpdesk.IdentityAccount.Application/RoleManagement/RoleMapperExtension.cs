using Helpdesk.IdentityAccount.Application.RoleManagement.DTOs;
using Microsoft.AspNetCore.Identity;

namespace Helpdesk.IdentityAccount.Application.RoleManagement;

public static class RoleMapperExtension
{
    internal static RoleDto MapToDto(this IdentityRole role)
    {
        return new RoleDto()
        {
            Id = Guid.Parse(role.Id),
            Name = role.Name
        };
    }

    internal static List<RoleDto> MapToDto(this IEnumerable<IdentityRole> roles)
    {
        var rolesDto = new List<RoleDto>();
        foreach (var role in roles)
        {
            rolesDto.Add(role.MapToDto());
        }
        return rolesDto;
    }
}
