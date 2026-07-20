using Helpdesk.Base.Domain.AggregationSystem.Interfaces;

namespace Helpdesk.Permission.Contracts.Entities;

public class PermissionBaseEntity : IEntity<Guid>
{
    public required Guid Id { get; set; }
    public required string Name { get; set; }
}