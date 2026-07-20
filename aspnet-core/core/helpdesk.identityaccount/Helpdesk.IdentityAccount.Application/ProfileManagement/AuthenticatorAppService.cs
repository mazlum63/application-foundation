using Helpdesk.Base.Domain.ExceptionHandling;
using Helpdesk.ExceptionHandling.Contract;
using Helpdesk.ExceptionHandling.Contract.ResultPattern;
using Helpdesk.IdentityAccount.Application.UserManagement.DTOs;
using Helpdesk.IdentityAccount.Domain;
using Helpdesk.IdentityAccount.Domain.ProfileManagement;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace Helpdesk.IdentityAccount.Application.ProfileManagement;

public class AuthenticatorAppService : IAuthenticatorAppService
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly SignInManager<ApplicationUser> signInManager;
    private readonly IHttpContextAccessor httpContextAccessor;

    public AuthenticatorAppService(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IHttpContextAccessor httpContextAccessor)
    {
        this.userManager = userManager;
        this.signInManager = signInManager;
        this.httpContextAccessor = httpContextAccessor;
    }

    public async Task<Result<string>> GenerateAuthenticatorKeyAsync()
    {
        var userResult = await CurrentUserGetter.GetAsync(httpContextAccessor, userManager);
        if (userResult.IsFailure)
            return ResultFactory.Failure<string>(userResult.ResponseInfo);

        var key = await userManager.GetAuthenticatorKeyAsync(userResult.Value);

        if (key is null)
        {
            await userManager.ResetAuthenticatorKeyAsync(userResult.Value);
            var newKey = await userManager.GetAuthenticatorKeyAsync(userResult.Value);

            if (newKey is null)
                return ResultFactory.Failure<string>();

            return ResultFactory.Success(newKey ?? string.Empty);
        }

        return ResultFactory.Success(key ?? string.Empty);
    }

    public async Task<Result> ResetAuthenticatorKeyAsync()
    {
        var userResult = await CurrentUserGetter.GetAsync(httpContextAccessor, userManager);
        if (userResult.IsFailure)
            return ResultFactory.Failure<ApplicationUserDto>(userResult.ResponseInfo);

        var result = await userManager.ResetAuthenticatorKeyAsync(userResult.Value);

        if (!result.Succeeded)
            return ResultFactory.FailureSimple(GeneralErrorCodes.InvalidRequest);

        return ResultFactory.SuccessSimple(ProfileInfoCodes.Authenticator.AuthKeyReset);
    }

    public async Task<Result<string>> GetAuthenticatorKeyAsync()
    {
        var userResult = await CurrentUserGetter.GetAsync(httpContextAccessor, userManager);
        if (userResult.IsFailure)
            return ResultFactory.Failure<string>(userResult.ResponseInfo);

        var key = await userManager.GetAuthenticatorKeyAsync(userResult.Value);

        if (key is null)
            return ResultFactory.Failure<string>();

        return ResultFactory.Success(key);
    }

    public async Task<Result<IEnumerable<string>>> ResetRecoveryCodesAsync()
    {
        var userResult = await CurrentUserGetter.GetAsync(httpContextAccessor, userManager);
        if (userResult.IsFailure)
            return ResultFactory.Failure<IEnumerable<string>>(userResult.ResponseInfo);

        var recoveryCodes = await userManager.GenerateNewTwoFactorRecoveryCodesAsync(userResult.Value, 10);

        if (recoveryCodes is null || !recoveryCodes.Any())
            return ResultFactory.Failure<IEnumerable<string>>();

        return ResultFactory.Success(recoveryCodes);
    }

    public async Task<Result<int>> GetRecoveryCodesCountAsync()
    {
        var userResult = await CurrentUserGetter.GetAsync(httpContextAccessor, userManager);
        if (userResult.IsFailure)
            return ResultFactory.Failure<int>(userResult.ResponseInfo);

        var codeCount = await userManager.CountRecoveryCodesAsync(userResult.Value);

        return ResultFactory.Success(codeCount);
    }

    public async Task<Result<IEnumerable<string>>> EnableAuthenticatorAsync(string code)
    {
        var userResult = await CurrentUserGetter.GetAsync(httpContextAccessor, userManager);
        if (userResult.IsFailure)
            return ResultFactory.Failure<IEnumerable<string>>(userResult.ResponseInfo);

        var resultValidation = await this.VerifyTokenAsync(userResult.Value, code);
        if (resultValidation.IsFailure)
            return ResultFactory.Failure<IEnumerable<string>>(resultValidation.ResponseInfo);

        var result = await userManager.SetTwoFactorEnabledAsync(userResult.Value, true);

        if (!result.Succeeded)
            return ResultFactory.FailureSimple<IEnumerable<string>>(GeneralErrorCodes.InvalidRequest);

        return await this.HandleRecoveryCodesAsync(userResult.Value);
    }

    public async Task<Result> DisableAuthenticatorAsync()
    {
        var userResult = await CurrentUserGetter.GetAsync(httpContextAccessor, userManager);
        if (userResult.IsFailure)
            return ResultFactory.Failure<ApplicationUserDto>(userResult.ResponseInfo);

        var result = await userManager.SetTwoFactorEnabledAsync(userResult.Value, false);

        if (!result.Succeeded)
            return ResultFactory.FailureSimple<IEnumerable<string>>(GeneralErrorCodes.InvalidRequest);

        return ResultFactory.SuccessSimple(ProfileInfoCodes.Authenticator.AuthKeyDisabled);
    }

    private async Task<Result> VerifyTokenAsync(ApplicationUser user, string code)
    {
        string tokenProvider = userManager.Options.Tokens.AuthenticatorTokenProvider;
        bool isCodeValid = await userManager.VerifyTwoFactorTokenAsync(user, tokenProvider, code);

        if (!isCodeValid)
            return ResultFactory.FailureSimple(GeneralErrorCodes.InvalidRequest);

        return ResultFactory.Success();
    }

    private async Task<Result<IEnumerable<string>>> HandleRecoveryCodesAsync(ApplicationUser user)
    {
        var recoveryCodesCount = await userManager.CountRecoveryCodesAsync(user);

        if (recoveryCodesCount <= 0)
        {
            var recoveryCodes = await userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, 10);
            if (recoveryCodes is null || !recoveryCodes.Any())
                return ResultFactory.Failure<IEnumerable<string>>();

            return ResultFactory.Success(recoveryCodes, new ResponseInfo(ProfileInfoCodes.Authenticator.AuthKeyEnabled));
        }

        return ResultFactory.Failure<IEnumerable<string>>();
    }
}
