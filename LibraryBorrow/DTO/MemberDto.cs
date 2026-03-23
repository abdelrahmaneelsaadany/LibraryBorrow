

using System.Diagnostics.Contracts;

namespace LibraryBorrow.DTO
{
    namespace LibraryBorrow.DTO
    {
        public class MemberDto
        {
            public int MemberId { get; set; }
            public string IdentityUserId { get; set; } = string.Empty;   // IdentityUser Id (GUID)

            public string UserName { get; set; } = string.Empty;

            public string Email { get; set; } = string.Empty;

            public decimal Fines { get; set; }

            public ICollection<BorrowRecordDto>? BorrowRecords { get; set; }
        }
    }


}
