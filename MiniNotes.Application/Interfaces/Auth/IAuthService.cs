
using MiniNotes.Application.Dtos.Auth;
using MiniNotes.Domain.Entities;

namespace MiniNotes.Application.Interfaces.Auth
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
        Task<AuthResponseDto> LoginAsync(LoginDto dto);

        Task<AuthResponseDto> GetMeAsync(string userId);
    }
}
