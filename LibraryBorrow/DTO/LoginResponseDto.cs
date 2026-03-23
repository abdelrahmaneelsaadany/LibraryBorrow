namespace LibraryBorrow.DTO
{
    public class LoginResponseDto
    {
        public IList<string> Roles { get; set; } = new List<string>(); // هنا انا عاملها تبقي ليست عشان ممكن اليوزر يبقي الاتنين Member and Admin
        public string Token { get; set; } = string.Empty;
    }
}
