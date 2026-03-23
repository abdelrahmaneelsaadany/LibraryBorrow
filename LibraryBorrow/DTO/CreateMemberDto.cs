namespace LibraryBorrow.DTO
{
    public class CreateMemberDto
    {
        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public decimal Fines { get; set; }
    }
}
