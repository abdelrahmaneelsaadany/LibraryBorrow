using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using LibraryBorrow.Repository;

namespace LibraryBorrow.Service
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _config;
        private readonly IMemberRepository _memberRepository;

        public TokenService(IConfiguration config, IMemberRepository memberRepository)
        {
            _config = config;
            _memberRepository = memberRepository;
        }

        public async Task<string> GenerateTokenAsync(IdentityUser user, IList<string> roles)
        {
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                new Claim(JwtRegisteredClaimNames.UniqueName, user.UserName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            // ✅ جلب الـ MemberId من الـ Repository حسب IdentityUser.Id
            var member = await _memberRepository.GetMemberByUserIdAsync(user.Id);
            if (member != null)
            {
                claims.Add(new Claim("memberId", member.Id.ToString()));
            }

            // إضافة الأدوار
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
                claims.Add(new Claim("role", role));
            }

            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JWT:Key"]));
            var signingCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["JWT:Issuer"],
                audience: _config["JWT:Audience"],
                claims: claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: signingCredentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
