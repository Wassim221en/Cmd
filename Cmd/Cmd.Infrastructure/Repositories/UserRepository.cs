using Cmd.Application.Shared.Interfaces;
using Cmd.Persestence.Data;
using Doraemon.Domain.Identity.Jwt;
using Doraemon.Domain.Primitives.Entity.Identity;
using Doraemon.Infrastructure.Persistence.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Cmd.Infrastructure.Repositories;

public class UserRepository : DoUserRepository, IUserRepository
{
    public UserRepository(CmdDbContext context, UserManager<DoraemonUser<Guid>> userManager) : base(context, userManager)
    {
    }
}