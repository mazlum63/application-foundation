using Helpdesk.Base.Domain.AggregationSystem.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Helpdesk.IdentityAccount.Domain;

public class ApplicationUser(string? name = null, string? surname = null) : IdentityUser, IEntity
{
    public string? Name { get; protected set; } = name;
    public string? Surname { get; protected set; } = surname;

    public void UpdateNameSurname(string? name, string? surname)
    {
        Name = name;
        Surname = surname;
    }
}