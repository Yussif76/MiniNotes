using MiniNotes.Application.Dtos.Auth;

namespace MiniNotes.Application.Interfaces.Auth
{
    public interface IAuthService
    {
        Task<RegisterResponseDto> RegisterAsync(RegisterDto dto);
        Task<AuthResponseDto> LoginAsync(LoginDto dto);

        Task<AuthResponseDto> GetMeAsync(string userId);

        Task<AuthResponseDto> Refresh(string refreshToken);
        Task LogOut(string refrehToken);
    }
}
