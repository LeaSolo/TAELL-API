using ApiAngularProject.DTO;
using ApiAngularProject.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiAngularProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<UserResponsDto>> Register([FromBody] UserCreateDto dto)
        {
            try
            {
                var createdUser = await _userService.CreateUserAsync(dto);
                return Ok(createdUser); // פשוט יותר מ-CreatedAtAction לצורך בדיקות
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginRequestDto dto)
        {
            // העברת השדות מה-Dto לפונקציית האימות ב-Service
            var response = await _userService.AuthenticateAsync(dto.Email, dto.PasswordHash);

            if (response == null)
            {
                return Unauthorized(new { message = "אימייל או סיסמה שגויים" });
            }

            return Ok(response);
        }
    }
}