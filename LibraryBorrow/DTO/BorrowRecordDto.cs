namespace LibraryBorrow.DTO
{
    public class BorrowRecordDto
    {
        public int Id { get; set; }

        public int MemberId { get; set; }

        public int BookId { get; set; }

        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public decimal Fine { get; set; } // دي غرامه وم كل record عليه غرامه 

    }
}
