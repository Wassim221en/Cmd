using System.ComponentModel.DataAnnotations.Schema;
using Doraemon.Domain.Primitives.Entity.Identity;

namespace Cmd.Domain.Entities.Security;



public class RefreshToken:DoraemonRefreshToken<Guid>
{
    public RefreshToken(string refreshTokenHash, DateTime expiresAt) : base(refreshTokenHash, expiresAt)
    {
    }
}