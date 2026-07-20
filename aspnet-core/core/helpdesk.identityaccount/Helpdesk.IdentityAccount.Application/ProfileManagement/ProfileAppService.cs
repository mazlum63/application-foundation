using Helpdesk.Base.Domain.ExceptionHandling;
using Helpdesk.ExceptionHandling.Contract;
using Helpdesk.ExceptionHandling.Contract.ResultPattern;
using Helpdesk.ExceptionHandling.Contract.ResultPattern.ProjectResults;
using Helpdesk.IdentityAccount.Application.EmailManagement;
using Helpdesk.IdentityAccount.Application.UserManagement;
using Helpdesk.IdentityAccount.Application.UserManagement.DTOs;
using Helpdesk.IdentityAccount.Domain;
using Helpdesk.IdentityAccount.Domain.ProfileManagement;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;

namespace Helpdesk.IdentityAccount.Application.ProfileManagement;

public class ProfileAppService : IProfileAppService
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly IHttpContextAccessor httpContextAccessor;
    private readonly IEmailAppService emailManager;
    private readonly SignInManager<ApplicationUser> signInManager;

    public ProfileAppService(UserManager<ApplicationUser> userManager, IHttpContextAccessor httpContextAccessor, IEmailAppService emailManager, SignInManager<ApplicationUser> signInManager)
    {
        this.userManager = userManager;
        this.httpContextAccessor = httpContextAccessor;
        this.emailManager = emailManager;
        this.signInManager = signInManager;
    }

    public async Task<Result<ApplicationUserDto>> GetMyProfileAsync()
    {
        var userResult = await CurrentUserGetter.GetAsync(httpContextAccessor, userManager);
        if (userResult.IsFailure)
            return ResultFactory.Failure<ApplicationUserDto>(userResult.ResponseInfo);

        var userDto = userResult.Value.MapToDto();

        var userRoles = await userManager.GetRolesAsync(userResult.Value);

        userDto.Roles = userRoles;

        return ResultFactory.Success(userDto);
    }

    public async Task<Result> EditProfileAsync(EditProfileDto input)
    {
        var userResult = await CurrentUserGetter.GetAsync(httpContextAccessor, userManager);
        if (userResult.IsFailure)
            return ResultFactory.Failure<ApplicationUserDto>(userResult.ResponseInfo);

        userResult.Value.UpdateNameSurname(input.Name, input.Surname);
        userResult.Value.UserName = input.Username;
        var result = await userManager.UpdateAsync(userResult.Value);

        if (!result.Succeeded)
            return ResultFactory.FailureSimple(GeneralErrorCodes.InvalidRequest);

        return ResultFactory.SuccessSimple(ProfileInfoCodes.Profile.ProfileUpdated);
    }

    public async Task<Result> ChangeEmailAsync(string email)
    {
        var userResult = await CurrentUserGetter.GetAsync(httpContextAccessor, userManager);
        if (userResult.IsFailure)
            return ResultFactory.Failure<ApplicationUserDto>(userResult.ResponseInfo);

        var emailOwner = await userManager.FindByEmailAsync(email);

        if (emailOwner is not null)
            return ResultFactory.FailureSimple(GeneralErrorCodes.InvalidRequest);

        await emailManager.SendEmailChangeTokenAsync(userResult.Value, email);

        return ResultFactory.SuccessSimple(ProfileInfoCodes.Profile.ChangeEmailSent);
    }

    public async Task<Result> ConfirmEmailChangeAsync(ConfirmEmailChangeDto input)
    {
        var user = await userManager.FindByIdAsync(input.UserId.ToString());
        if (user is not null)
        {
            var code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(input.Code));
            var result = await userManager.ChangeEmailAsync(user, input.Email, code);
            if (result.Succeeded)
                return ResultFactory.SuccessSimple(ProfileInfoCodes.Profile.EmailUpdated);
        }

        return ResultFactory.FailureSimple(GeneralErrorCodes.InvalidRequest);
    }

    public async Task<Result> ChangePasswordAsync(ChangePasswordDto input)
    {
        var userResult = await CurrentUserGetter.GetAsync(httpContextAccessor, userManager);
        if (userResult.IsFailure)
            return ResultFactory.Failure<ApplicationUserDto>(userResult.ResponseInfo);

        var result = await userManager.ChangePasswordAsync(userResult.Value, input.CurrentPassword, input.PasswordGroup.Password);

        if (!result.Succeeded)
            return ResultFactory.FailureSimple(GeneralErrorCodes.InvalidRequest);

        await signInManager.RefreshSignInAsync(userResult.Value);

        return ResultFactory.SuccessSimple(ProfileInfoCodes.Profile.PasswordUpdated);
    }

    public async Task<Result> DeleteUserAsync(string password)
    {
        var userResult = await CurrentUserGetter.GetAsync(httpContextAccessor, userManager);
        if (userResult.IsFailure)
            return ResultFactory.Failure<ApplicationUserDto>(userResult.ResponseInfo);

        var isPasswordCorrect = await userManager.CheckPasswordAsync(userResult.Value, password);

        if (!isPasswordCorrect)
            return new HelpdeskBadRequestResult(ProfileErrorCodes.Profile.InvalidCurrentPassword);

        var result = await userManager.DeleteAsync(userResult.Value);

        if (!result.Succeeded)
            return new HelpdeskBadRequestResult();

        await signInManager.SignOutAsync();

        return ResultFactory.SuccessSimple(ProfileInfoCodes.Profile.AccountDeleted);
    }
}