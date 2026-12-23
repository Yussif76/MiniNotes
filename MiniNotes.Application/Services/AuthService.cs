using MiniNotes.Application.Dtos.Auth;
using MiniNotes.Application.Interfaces.Auth;
using MiniNotes.Domain.Entities;

namespace MiniNotes.Application.Services
{
    public class AuthService : IAuthService
    {
        private const int RefreshTokenDays = 7;
        private readonly IAuthRepository _repository;
        private readonly IAuthTokenGenerate _tokenGenerate;
        private readonly IRefreshTokenRepository _refreshRepo;

        public AuthService(IAuthRepository repository, IAuthTokenGenerate tokenGenerate, IRefreshTokenRepository refreshRepo)
        {
            _repository = repository;
            _tokenGenerate = tokenGenerate;
            _refreshRepo = refreshRepo;
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            var userExist = await _repository.GetUserByNameAsync(dto.UserName);
            if (userExist == null)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "InCorrect Email or Password"
                };
            }
            if( await _repository.ValidatePasswoedAsync(userExist, dto.Password))
            {
                var roles = await _repository.GetRolesAsync(userExist);

                var token = _tokenGenerate.GenerateToken(userExist.Id, userExist.UserName!, roles);
                var refreshToken = _tokenGenerate.GenerateRefreshToken();
                await _refreshRepo.AddAsync(new RefreshToken
                {
                    TokenHash = _tokenGenerate.HashAsync(refreshToken),
                    UserId = userExist.Id,
                    ExpiresAt = DateTime.UtcNow.AddDays(RefreshTokenDays)
                });
                return new AuthResponseDto
                {
                    Success = true,
                    Message = "Login Successfully",
                    UserName = userExist.UserName!,
                    Token = token,
                    RefreshToken= refreshToken
                };
            }
            return new AuthResponseDto
            {
                Success = false,
                Message = "InCorrect Email or Password"
            };
        }

        public async Task<RegisterResponseDto> RegisterAsync(RegisterDto dto)
        {
            var userExist = await _repository.GetUserByNameAsync(dto.UserName);
            if(userExist != null)
            {
                return new RegisterResponseDto
                {
                    Success = false,
                    Message = "UserName Already exist",
                    UserName = dto.UserName,
                };
            }
            ApplicationUser user = new ApplicationUser
            {
                UserName = dto.UserName
            };
            var created = await _repository.CreateUserAsync(user, dto.Password);

            if (!created.Success)
            {
                return new RegisterResponseDto
                {
                    Success = false,
                    Message = string.Join(", ", created.Errors),
                    UserName = dto.UserName
                };
            }
            var roleAssigned = await _repository.AddRoleAsync(user, "User");
            if (!roleAssigned)
            {
                return new RegisterResponseDto
                {
                    Success = false,
                    Message = "Account created but role assignment failed. Contact support.",
                    UserName = dto.UserName
                };
            }
            return new RegisterResponseDto
            {
                Success = true,
                Message = "Register Successfully",
                UserName = user.UserName
            };
        }

        public async Task<AuthResponseDto> GetMeAsync(string userId)
        {
            var user = await _repository.GetUserByIdAsync(userId);
            if (user == null)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "No User Found"
                };
            }
            return new AuthResponseDto
            {
                Success = true,
                Message = "Success",
                UserName = user.UserName ?? string.Empty
            };
        }

        public async Task<AuthResponseDto> Refresh(string refreshToken)
        {
            var fail = new AuthResponseDto { Success = false, Message = "Invalid Refresh Token" };
            var stored = await _refreshRepo.GetByHashAsync(_tokenGenerate.HashAsync(refreshToken));
            if (stored == null) return fail;

            // 2) ملغي واتستخدم تاني = علامة سرقة
            if (stored.RevokedAt != null)
            {
                await _refreshRepo.RevokeAllUserTokens(stored.UserId);
                return fail;
            }

            // 3) منتهي
            if (stored.ExpiresAt <= DateTime.UtcNow) return fail;
            // 4) اليوزر لسه موجود؟
            var user = await _repository.GetUserByIdAsync(stored.UserId);
            if (user == null) return fail;

            // 5) Rotation: توكن جديد بدل القديم
            var newRefreshToken = _tokenGenerate.GenerateRefreshToken();
            var newEntity = new RefreshToken
            {
                TokenHash = _tokenGenerate.HashAsync(newRefreshToken),
                UserId = user.Id,
                ExpiresAt = DateTime.UtcNow.AddDays(RefreshTokenDays)
            };
            stored.ReplacedByToken = newEntity.TokenHash;
            await _refreshRepo.RotateAsync(stored, newEntity);

            // 6) Access Token جديد
            var roles = await _repository.GetRolesAsync(user);
            var accessToken = _tokenGenerate.GenerateToken(user.Id, user.UserName!, roles);

            return new AuthResponseDto
            {
                Success = true,
                Message = "Token refreshed",
                UserName = user.UserName!,
                Token = accessToken,
                RefreshToken = newRefreshToken
            };
        }

        public async Task LogOut(string refrehToken)
        {
            var stored = await _refreshRepo.GetByHashAsync(refrehToken);
            if (stored == null || stored.RevokedAt != null) return;

            await _refreshRepo.RevokeAsync(stored);
        }
    }
}
