namespace LibraryBorrow.Models
{
    public class Book
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Author { get; set; } = string.Empty;

        public bool isAvailable { get; set; }

        public ICollection<BorrowRecord> BorrowRecords { get; set; } 
    }
}
