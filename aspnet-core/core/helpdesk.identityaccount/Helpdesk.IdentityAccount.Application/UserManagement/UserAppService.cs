using Helpdesk.Base.Application.DTOs;
using Helpdesk.Base.Domain.ExceptionHandling;
using Helpdesk.Base.Domain.Repositories.Interfaces;
using Helpdesk.ExceptionHandling.Contract;
using Helpdesk.ExceptionHandling.Contract.ResultPattern;
using Helpdesk.IdentityAccount.Application.AdminManagement.DTOs;
using Helpdesk.IdentityAccount.Application.EmailManagement;
using Helpdesk.IdentityAccount.Application.UserManagement.DTOs;
using Helpdesk.IdentityAccount.Domain;
using Helpdesk.IdentityAccount.Domain.RoleManagement;
using Helpdesk.Permission.Contracts.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Helpdesk.IdentityAccount.Application.UserManagement;

public class UserAppService : IUserAppService
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly IEmailAppService emailManager;
    private readonly IRepository<PermissionGrant, Guid> permissionGrantRepository;

    public UserAppService(
        UserManager<ApplicationUser> userManager,
        IEmailAppService emailManager,
        IRepository<PermissionGrant, Guid> permissionGrantRepository)
    {
        this.userManager = userManager;
        this.emailManager = emailManager;
        this.permissionGrantRepository = permissionGrantRepository;
    }

    public async Task<Result<PagedResultDto<ApplicationUserDto>>> GetUsersAsync(PagedResultRequestDto input, string? searchTerm)
    {
        var usersQuery = userManager.Users.AsQueryable();
        List<ApplicationUser> pagedUsers;

        if (!string.IsNullOrWhiteSpace(searchTerm))
            usersQuery = usersQuery.Where(u => u.UserName!.Contains(searchTerm));

        int usersCount = await usersQuery.CountAsync();

        pagedUsers = await usersQuery
        .Skip(input.PageNumber * input.TakeCount)
        .Take(input.TakeCount)
        .ToListAsync();


        return await HandleUserRolesAsync(pagedUsers, usersCount);
    }

    public async Task<Result<ApplicationUserDto>> GetUserAsync(Guid userId)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());

        if (user is null)
            return ResultFactory.FailureSimple<ApplicationUserDto>(GeneralErrorCodes.InvalidRequest);

        var userRoles = await userManager.GetRolesAsync(user);

        var userDto = user.MapToDto();
        userDto.Roles = userRoles;

        return await Task.FromResult(ResultFactory.Success(userDto));
    }

    public async Task<Result<IList<string>>> GetUserRolesAsync(Guid userId)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());

        if (user is null)
            return ResultFactory.FailureSimple<IList<string>>(GeneralErrorCodes.InvalidRequest);

        var roles = await userManager.GetRolesAsync(user);

        return ResultFactory.Success(roles);
    }

    public async Task<Result> CreateAsync(UserCreateEditDto input)
    {
        var result = await CheckUserExistsAsync(input.Email, input.UserName);
        if (result.IsFailure)
            return result;

        var newUserResult = await CreateNewUserAsync(input);
        if (newUserResult.IsFailure)
            return newUserResult;

        if (input.UserRoles is not null)
            await this.UpdateUserRolesAsync(newUserResult.Value, input.UserRoles);

        await emailManager.SendEmailConfirmationTokenAsync(newUserResult.Value);

        return ResultFactory.SuccessSimple(UserInfoCodes.UserCreated);
    }

    public async Task<Result> ChangeUserAsync(Guid userId, UserCreateEditDto input)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());

        if (user is null)
            return ResultFactory.FailureSimple(GeneralErrorCodes.InvalidRequest);

        var validationResult = await ValidateUniqueFieldsAsync(user, input);
        if (validationResult.IsFailure)
            return validationResult;

        this.UpdateUserDetailsAsync(user, input);

        await userManager.UpdateAsync(user);

        if (input.UserRoles is not null)
        {
            var updatedUser = await userManager.FindByIdAsync(userId.ToString());
            await this.UpdateUserRolesAsync(updatedUser!, input.UserRoles);
        }

        return ResultFactory.SuccessSimple(UserInfoCodes.UserUpdated);
    }

    public async Task<Result> DeleteUserAsync(Guid userId)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return ResultFactory.FailureSimple(GeneralErrorCodes.InvalidRequest);

        var result = await userManager.DeleteAsync(user);

        if (!result.Succeeded)
            return ResultFactory.FailureSimple(GeneralErrorCodes.InvalidRequest);

        await DeleteUsersPermissionsAsync(userId);

        return ResultFactory.SuccessSimple(UserInfoCodes.UserDeleted);
    }

    private void UpdateUserDetailsAsync(ApplicationUser user, UserCreateEditDto input)
    {
        if (!string.IsNullOrWhiteSpace(input.Email) && user.Email != input.Email)
            user.Email = input.Email;

        if (!string.IsNullOrWhiteSpace(input.Password))
            user.PasswordHash = userManager.PasswordHasher.HashPassword(user, input.Password);

        if (!string.IsNullOrWhiteSpace(input.Phone))
        {
            user.PhoneNumber = input.Phone;
            user.PhoneNumberConfirmed = true;
        }

        user.LockoutEnd = input.Active ? null : DateTime.UtcNow.AddYears(999);
        user.LockoutEnabled = input.LockoutEnabled;

        if (!string.IsNullOrWhiteSpace(input.UserName))
            user!.UserName = input.UserName;

        user!.UpdateNameSurname(input.Name, input.Surname);
    }

    private async Task<Result<PagedResultDto<ApplicationUserDto>>> HandleUserRolesAsync(List<ApplicationUser> users, int totalCount)
    {
        List<ApplicationUserDto> userDtos = [];
        foreach (var user in users)
        {
            var userDto = user.MapToDto();

            var userRoles = await userManager.GetRolesAsync(user);
            if (userRoles.Count > 0)
                userDto.Roles = userRoles;

            userDtos.Add(userDto);
        }

        return ResultFactory.Success(new PagedResultDto<ApplicationUserDto>(totalCount, userDtos));
    }

    private async Task<Result> CheckUserExistsAsync(string email, string username)
    {
        var isEmailExist = await userManager.FindByEmailAsync(email);

        if (isEmailExist is not null)
            return ResultFactory.FailureSimple(UserErrorCodes.EmailAlreadyExists);

        var isUserNameExist = await userManager.FindByNameAsync(username);

        if (isUserNameExist is not null)
            return ResultFactory.FailureSimple(UserErrorCodes.UserAlreadyExists);

        return ResultFactory.Success();
    }

    private async Task<Result<ApplicationUser>> CreateNewUserAsync(UserCreateEditDto input)
    {
        ApplicationUser newUser = new(input.Name, input.Surname)
        {
            UserName = input.UserName,
            Email = input.Email,
            LockoutEnd = input.Active ? null : DateTime.UtcNow.AddYears(999),
            LockoutEnabled = input.LockoutEnabled
        };

        IdentityResult identityResult = await userManager.CreateAsync(newUser, input.Password!);

        if (!identityResult.Succeeded)
            return ResultFactory.FailureSimple<ApplicationUser>(GeneralErrorCodes.Default);

        return ResultFactory.Success(newUser);
    }

    private async Task<Result> ValidateUniqueFieldsAsync(ApplicationUser user, UserCreateEditDto input)
    {
        if (user.Email != input.Email)
        {
            var emailsUser = await userManager.FindByEmailAsync(input.Email);

            if (emailsUser is not null)
                return ResultFactory.FailureSimple(UserErrorCodes.EmailAlreadyExists);
        }

        if (user.UserName != input.UserName)
        {
            var usernamesUser = await userManager.FindByNameAsync(input.UserName);

            if (usernamesUser is not null)
                return ResultFactory.FailureSimple(UserErrorCodes.UserAlreadyExists);
        }

        return ResultFactory.Success();
    }

    private async Task UpdateUserRolesAsync(ApplicationUser user, Dictionary<string, bool> roles)
    {
        var rolesToAdd = roles.Where(kv => kv.Value).Select(kv => kv.Key);
        var rolesToRemove = roles.Where(kv => !kv.Value).Select(kv => kv.Key);

        await userManager.AddToRolesAsync(user, rolesToAdd);
        await userManager.RemoveFromRolesAsync(user, rolesToRemove);
    }

    private async Task DeleteUsersPermissionsAsync(Guid userId)
    {
        var permissionGrants = await permissionGrantRepository.GetListAsync(p => p.ProviderId == userId);

        if (permissionGrants is not null)
        {
            foreach (var permissionGrant in permissionGrants)
                await permissionGrantRepository.DeleteAsync(pg => pg.Id == permissionGrant.Id);
        }

        await permissionGrantRepository.SaveChangesAsync();
    }
}