using Cmd.Domain.Entities;
using Cmd.Domain.Entities.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Cmd.Persestence.Data;

public class CmdDbContext:IdentityDbContext<User,Role,Guid>
{
    public CmdDbContext(DbContextOptions<CmdDbContext> options) : base(options)
    {
        
    }
    public DbSet<Employee> Employees { get; set; }
}