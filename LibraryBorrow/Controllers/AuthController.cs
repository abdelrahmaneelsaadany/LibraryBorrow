using LibraryBorrow.DTO;
using LibraryBorrow.Service;
using Microsoft.AspNetCore.Mvc;

namespace LibraryBorrow.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid data");

            var response = await _authService.Register(dto);
            return Ok(response);
        }


        [HttpPost("login")]

        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid data");
            var response = await _authService.Login(dto);
            return Ok(response);
        }


    }
}
