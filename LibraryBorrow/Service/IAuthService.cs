using LibraryBorrow.DTO;

namespace LibraryBorrow.Service
{
    public interface IAuthService
    {
        Task<RegisterResponseDto> Register(RegisterDto dto);
        Task<LoginResponseDto> Login(LoginDto dto);
    }
}
