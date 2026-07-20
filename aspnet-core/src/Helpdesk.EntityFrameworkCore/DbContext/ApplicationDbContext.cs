using Helpdesk.Base.EFCore;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.EntityFrameworkCore.DbContext;

public class ApplicationDbContext : BaseDbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions options) : base(options) { }
}