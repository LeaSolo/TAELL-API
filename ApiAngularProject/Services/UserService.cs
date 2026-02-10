using ApiAngularProject.DTO;
using ApiAngularProject.Interfaces;
using static ApiAngularProject.Models.User;
using ApiAngularProject.Models;
using ApiAngularProject.Repositories;

namespace ApiAngularProject.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;
        private readonly IConfiguration _configuration;
        public UserService(IUserRepository userRepository, ITokenService tokenService, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
            _configuration = configuration;
        }
        public async Task<IEnumerable<UserResponsDto>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllAsync();
            return users.Select(MapToResponseDto);
        }
        public async Task<UserResponsDto?> GetUserByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            return user == null ? null : MapToResponseDto(user);
        }
        public async Task<UserResponsDto> CreateUserAsync(UserCreateDto userCreateDto)
        {
            var user = new User
            {
                Name = userCreateDto.Name,
                Email = userCreateDto.Email,
                Phone = userCreateDto.Phone,
                RoleUser = Role.user,
                PasswordHash = HashPassword(userCreateDto.Password)
            };
            var createdUser = await _userRepository.CreateAsync(user);
            return MapToResponseDto(createdUser);
        }

        public async Task<LoginResponseDto?> AuthenticateAsync(string email, string password)
        {
            var user = await _userRepository.GetByEmailAsync(email);

            if (user == null) return null;

            // אימות סיסמה (Base64 כפי שהגדרת)
            var hashedPassword = HashPassword(password);
            if (user.PasswordHash != hashedPassword) return null;

            // שליחת ה-Role (כמחרוזת) ליצירת הטוקן
            var token = _tokenService.GenerateToken(
                user.Id,
                user.Email,
                user.Name,
                user.RoleUser.ToString() // כאן עובר ה-Enum כטקסט ("manager" או "1")
            );

            var expiryMinutes = _configuration.GetValue<int>("JwtSettings:ExpiryMinutes", 60);

            return new LoginResponseDto
            {
                Token = token,
                TokenType = "Bearer",
                ExpiresIn = expiryMinutes * 60,
                User = MapToResponseDto(user)
            };
        }

        private static UserResponsDto MapToResponseDto(User user)
        {
            return new UserResponsDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Phone = user.Phone,
            };
        }


        private static string HashPassword(string password)
        {
            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
        }

        

        
    }
}
