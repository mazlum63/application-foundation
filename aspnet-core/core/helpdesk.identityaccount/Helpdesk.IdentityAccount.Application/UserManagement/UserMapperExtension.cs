using Helpdesk.IdentityAccount.Application.UserManagement.DTOs;
using Helpdesk.IdentityAccount.Domain;

namespace Helpdesk.IdentityAccount.Application.UserManagement;

internal static class UserMapperExtension
{
    public static ApplicationUserDto MapToDto(this ApplicationUser user)
    {
        return new ApplicationUserDto()
        {
            Id = Guid.Parse(user.Id),
            UserName = user.UserName,
            Name = user.Name,
            Surname = user.Surname,
            Email = user.Email,
            EmailConfirmed = user.EmailConfirmed,
            PhoneNumber = user.PhoneNumber,
            PhoneNumberConfirmed = user.PhoneNumberConfirmed,
            LockoutEnd = user.LockoutEnd,
            LockoutEnabled = user.LockoutEnabled,
            TwoFactorEnabled = user.TwoFactorEnabled,
            ConcurrencyStamp = user.ConcurrencyStamp,
            AccessFailedCount = user.AccessFailedCount
        };
    }

    public static List<ApplicationUserDto> MapToDto(this IEnumerable<ApplicationUser> users)
    {
        var userDtos = new List<ApplicationUserDto>();
        foreach (var user in users)
        {
            userDtos.Add(MapToDto(user));
        }
        return userDtos;
    }
}