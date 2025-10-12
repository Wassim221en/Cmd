using Doraemon.Domain.Primitives.Entity.Identity;

namespace Cmd.Domain.Entities.Security;

public class RefreshToken:DoraemonRefreshToken<Guid>
{
    public RefreshToken(Guid userId, string refreshTokenHash, DateTime expiresAt) : base(userId, refreshTokenHash, expiresAt)
    {
    }
    public Guid UserId { get; private set; }
    public User User { get; private set; }
}