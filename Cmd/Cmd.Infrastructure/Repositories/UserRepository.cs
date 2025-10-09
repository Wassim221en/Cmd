using Cmd.Application.Shared.Interfaces;
using Doraemon.Domain.Primitives.Entity.Identity;
using Doraemon.Infrastructure.Persistence.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Cmd.Infrastructure.Repositories;

public class UserRepository:DoUserRepository,IUserRepository
{
    public UserRepository(DbContext context, UserManager<DoraemonUser<Guid>> userManager) : base(context, userManager)
    {
    }
}