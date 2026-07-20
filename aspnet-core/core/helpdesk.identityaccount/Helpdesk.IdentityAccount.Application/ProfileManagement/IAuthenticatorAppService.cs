using Helpdesk.Base.Domain.ExceptionHandling;

namespace Helpdesk.IdentityAccount.Application.ProfileManagement;

public interface IAuthenticatorAppService
{
    Task<Result<string>> GenerateAuthenticatorKeyAsync();
    Task<Result> ResetAuthenticatorKeyAsync();
    Task<Result<string>> GetAuthenticatorKeyAsync();
    Task<Result<IEnumerable<string>>> ResetRecoveryCodesAsync();
    Task<Result<int>> GetRecoveryCodesCountAsync();
    Task<Result<IEnumerable<string>>> EnableAuthenticatorAsync(string code);
    Task<Result> DisableAuthenticatorAsync();
}
