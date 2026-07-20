using Helpdesk.Base.Domain.ExceptionHandling;
using Helpdesk.ExceptionHandling.Contract.ResultPattern;
using Helpdesk.IdentityAccount.Domain;
using Helpdesk.IdentityAccount.Domain.ProfileManagement;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace Helpdesk.IdentityAccount.Application.ProfileManagement;

public static class CurrentUserGetter
{
    public static async Task<Result<ApplicationUser>> GetAsync(IHttpContextAccessor httpContextAccessor, UserManager<ApplicationUser> userManager)
    {
        var currentUser = httpContextAccessor.HttpContext!.User;
        var userId = currentUser.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;

        if (userId is not null)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user is not null)
                return ResultFactory.Success(user);
        }

        return ResultFactory.FailureSimple<ApplicationUser>(ProfileErrorCodes.Profile.InvalidCurrentPassword);
    }
}
