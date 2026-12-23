
using MiniNotes.Application.Dtos.Auth;
using MiniNotes.Domain.Entities;

namespace MiniNotes.Application.Interfaces.Auth
{
    public interface IAuthRepository
    {
        Task<UserCreationResult> CreateUserAsync(ApplicationUser user, string password);
        Task<ApplicationUser?> GetUserByNameAsync(string userName);
        Task<bool> ValidatePasswoedAsync(ApplicationUser user, string password);

        Task<ApplicationUser?> GetUserByIdAsync(string userId);

        // roles
        Task<bool> AddRoleAsync(ApplicationUser user, string roleName);
        Task<IList<string>> GetRolesAsync(ApplicationUser user);
        Task<bool> DeleteUserAsync(ApplicationUser user);
    }
}
