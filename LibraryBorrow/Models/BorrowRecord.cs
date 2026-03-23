using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace LibraryBorrow.Models
{
    public class BorrowRecord
    {
        public int Id { get; set; }

        [ForeignKey("Member")]
        public int MemberId { get; set; }
        [ForeignKey("Book")]
        public int BookId { get; set; }


        public DateTime BorrowDate { get; set; }


        public DateTime DueDate { get; set; }


        public DateTime? ReturnDate { get; set; }
        public decimal Fine { get; set; }

        public Book? Book { get; set; }

        public Member? Member { get; set; }
    }
}
