namespace LibraryBorrow.DTO
{
    public class UpdateBookDto
    {

        public string Title { get; set; } = string.Empty;

        public string Author { get; set; } = string.Empty;

        public bool IsAvilable { get; set; }
    }
}
