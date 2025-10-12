using Cmd.Domain.Entities.Security;
using Doraemon.Domain.Primitives.Entity.Identity;
using Doraemon.Domain.Primitives.Entity.Interface;

namespace Cmd.Domain.Entities;

public class User:DoraemonUser<Guid>,IBaseEntity
{
    
}