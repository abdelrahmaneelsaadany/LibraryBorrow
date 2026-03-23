using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryBorrow.DTO
{

    public class CreateBorrowRecordDto
    {

        public int BookId { get; set; }

        // غالبًا مش محتاج تبعته من العميل، هيتحدد أوتوماتيك في السيرفيس
        public DateTime? BorrowDate { get; set; } = DateTime.Now;

        public DateTime DueDate { get; set; }
    }
}

