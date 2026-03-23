using LibraryBorrow.Models;

namespace LibraryBorrow.Repository
{
    public interface IBookRepository
    {
        Task<IEnumerable<Book>> GetAllBooksAsync();
        Task<Book?> GetBookByIdAsync(int id);

        Task<Book> CreateBookAsync(Book book);

        Task<Book?> UpdateBookAsync(Book book);

        Task<bool> DeleteBookAsync(int id);
    }
}
