using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace LibraryBorrow.Models
{
    public class Member
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        //public string Password { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public decimal Fines { get; set; }

        public string? IdentityUserId { get; set; }
        public IdentityUser? IdentityUser { get; set; }
        public ICollection<BorrowRecord>? BorrowRecords { get; set; }


    }
}
