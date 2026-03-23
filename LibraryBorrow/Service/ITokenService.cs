using Microsoft.AspNetCore.Identity;

namespace LibraryBorrow.Service
{
    public interface ITokenService
    {
        Task<string> GenerateTokenAsync(IdentityUser user, IList<string> roles);
    }
}
