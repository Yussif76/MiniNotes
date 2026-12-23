using MiniNotes.Domain.Entities;

namespace MiniNotes.Application.Interfaces.Auth
{
    public interface IRefreshTokenRepository
    {
        Task AddAsync(RefreshToken token);
        Task<RefreshToken?> GetByHashAsync(string hashToken);
        Task RevokeAsync(RefreshToken token);
        Task RotateAsync(RefreshToken oldToken, RefreshToken newToken);
        Task RevokeAllUserTokens(string userId);
    }
}
