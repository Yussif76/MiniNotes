
namespace MiniNotes.Application.Interfaces.Auth
{
    public interface IAuthTokenGenerate
    {
        public string GenerateToken(string userId, string userName);
    }
}
