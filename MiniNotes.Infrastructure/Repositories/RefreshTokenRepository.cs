using Microsoft.EntityFrameworkCore;
using MiniNotes.Application.Interfaces.Auth;
using MiniNotes.Domain.Entities;
using MiniNotes.Infrastructure.Data;

namespace MiniNotes.Infrastructure.Repositories
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly AppDbContext _context;
        public RefreshTokenRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(RefreshToken token)
        {
            await _context.RefreshTokens.AddAsync(token);
            await _context.SaveChangesAsync();
        }

        public async Task<RefreshToken?> GetByHashAsync(string hashToken)
        {
            return await _context.RefreshTokens
                            .FirstOrDefaultAsync(r => r.TokenHash==hashToken);
        }

        public async Task RevokeAllUserTokens(string userId)
        {
            var tokens = await _context.RefreshTokens
                .Where(r => r.UserId == userId && r.RevokedAt == null)
                .ToListAsync();
                
            foreach(var tok in tokens)
            {
                tok.RevokedAt = DateTime.UtcNow;
            }
            await _context.SaveChangesAsync();
        }
        public async Task RevokeAsync(RefreshToken token)
        {
            token.RevokedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        public async Task RotateAsync(RefreshToken oldToken, RefreshToken newToken)
        {
            oldToken.RevokedAt = DateTime.UtcNow;
            await _context.RefreshTokens.AddAsync(newToken);
            await _context.SaveChangesAsync();
        }
    }
}
