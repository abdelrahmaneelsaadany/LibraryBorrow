using LibraryBorrow.DTO;
using Microsoft.AspNetCore.Identity;

namespace LibraryBorrow.Service
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ITokenService _tokenService;
        private readonly IMemberService _memberService;

        public AuthService(UserManager<IdentityUser> userManager,
                           SignInManager<IdentityUser> signInManager,
                           ITokenService tokenService,
                           RoleManager<IdentityRole> roleManager,
                           IMemberService memberService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
            _roleManager = roleManager;
            _memberService = memberService;
        }

        public async Task<RegisterResponseDto> Register(RegisterDto dto)
        {
            var user = new IdentityUser { UserName = dto.UserName, Email = dto.Email };
            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new Exception(errors);
            }

            if (!await _roleManager.RoleExistsAsync(dto.Role))
            {
                throw new Exception("Role does not exist");
            }
            await _userManager.AddToRoleAsync(user, dto.Role);

            if (dto.Role == "Member")
            {
                var member = new CreateMemberDto
                {
                    Name = dto.UserName,
                    Email = dto.Email,
                    Fines = 0,
                };
                await _memberService.CreateMemberAsync(member, user.Id);
            }

            return new RegisterResponseDto { };
        }

        public async Task<LoginResponseDto> Login(LoginDto dto)
        {
            var userFromDB = await _userManager.FindByNameAsync(dto.UserName);
            if (userFromDB == null)
            {
                throw new Exception("This UserName is Invalid");
            }

            var result = await _signInManager.CheckPasswordSignInAsync(userFromDB, dto.Password, false);
            if (!result.Succeeded)
            {
                throw new Exception("Wrong Password!");
            }

            // 🟢 التغيير هنا: استخدام الدالة async
            var roles = await _userManager.GetRolesAsync(userFromDB);
            var token = await _tokenService.GenerateTokenAsync(userFromDB, roles);

            return new LoginResponseDto
            {
                Roles = roles,
                Token = token,
            };
        }
    }
}
