using System.ComponentModel.DataAnnotations;

namespace LibraryBorrow.DTO
{
    public class RegisterDto
    {

        [Required]

        public string UserName { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = string.Empty;


    }
}
