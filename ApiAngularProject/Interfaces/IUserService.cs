using ApiAngularProject.DTO;

namespace ApiAngularProject.Interfaces
{
    public interface IUserService
    {
        Task<LoginResponseDto?> AuthenticateAsync(string email, string password);
        Task<UserResponsDto> CreateUserAsync(UserCreateDto userCreateDto);
        
        Task<IEnumerable<UserResponsDto>> GetAllUsersAsync();
        Task<UserResponsDto?> GetUserByIdAsync(int id);
        
    }
}