using MiniNotes.Application.Dtos.Auth;
using MiniNotes.Application.Interfaces.Auth;
using MiniNotes.Domain.Entities;

namespace MiniNotes.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _repository;
        private readonly IAuthTokenGenerate _tokenGenerate;

        public AuthService(IAuthRepository repository, IAuthTokenGenerate tokenGenerate)
        {
            _repository = repository;
            _tokenGenerate = tokenGenerate;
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
                var token = _tokenGenerate.GenerateToken(userExist.Id, userExist.UserName!);
                return new AuthResponseDto
                {
                    Success = true,
                    Message = "Login Successfully",
                    UserName = userExist.UserName!,
                    Token = token
                };
            }
            return new AuthResponseDto
            {
                Success = false,
                Message = "InCorrect Email or Password"
            };
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
        {
            var userExist = await _repository.GetUserByNameAsync(dto.UserName);
            if(userExist != null)
            {
                return new AuthResponseDto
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
                return new AuthResponseDto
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
    }
}
