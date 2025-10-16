using Cmd.Domain.Entities;

namespace Cmd.Application.Shared.Interfaces;

public interface IUserRepository:IDoUserRepository<User,Guid>
{
    
}