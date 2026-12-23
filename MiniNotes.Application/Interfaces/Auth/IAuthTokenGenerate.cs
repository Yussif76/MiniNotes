
namespace MiniNotes.Application.Interfaces.Auth
{
    public interface IAuthTokenGenerate
    {
        public string GenerateToken(string userId, string userName, IEnumerable<string> roles);

        public string GenerateRefreshToken();
        public string HashAsync(string token);

    }
}
