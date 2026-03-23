using LibraryBorrow.DTO;
using LibraryBorrow.Models;
using LibraryBorrow.Repository;

namespace LibraryBorrow.Service
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _repository;

        public BookService(IBookRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<BookDto>> GetAllBooksAsync()
        {
            var Books = await _repository.GetAllBooksAsync();

            return Books.Select(x => new BookDto
            {
                Id = x.Id,
                Title = x.Title,
                Author = x.Author,
                IsAvailable = x.isAvailable

            }).ToList();
        }

        public async Task<BookDto?> GetBookByIdAsync(int id)
        {
            var bookFromDb = await _repository.GetBookByIdAsync(id);
            if (bookFromDb == null) return null;

            return new BookDto
            {
                Id = bookFromDb.Id,
                Title = bookFromDb.Title,
                Author = bookFromDb.Author,
                IsAvailable = bookFromDb.isAvailable
            };
        }

        public async Task<BookDto> CreateBookAsync(CreateBookDto createBookDto)
        {
            var book = new Book
            {
                Title = createBookDto.Title,
                Author = createBookDto.Author,
                isAvailable = createBookDto.IsAvilable,
            };

            await _repository.CreateBookAsync(book);

            return new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                IsAvailable = book.isAvailable,
            };
        }

        public async Task<BookDto?> UpdateBookAsync(int id, UpdateBookDto updateBookDto)
        {
            var bookFromDb = await _repository.GetBookByIdAsync(id);
            if (bookFromDb == null) return null;

            // تحديث القيم
            bookFromDb.Title = updateBookDto.Title;
            bookFromDb.Author = updateBookDto.Author;
            bookFromDb.isAvailable = updateBookDto.IsAvilable; // ✅ تأكد من اسم الخاصية

            // تحديث في الداتابيز
            var updated = await _repository.UpdateBookAsync(bookFromDb);

            if (updated == null) return null;

            // تحويل النتيجة إلى DTO للرجوع بها
            return new BookDto
            {
                Id = updated.Id,
                Title = updated.Title,
                Author = updated.Author,
                IsAvailable = updated.isAvailable
            };
        }
        public async Task<bool> DeleteBookAsync(int id)
        {
            var bookFromDb = await _repository.GetBookByIdAsync(id);
            if (bookFromDb == null) return false;

            await _repository.DeleteBookAsync(id);
            return true;
        }
    }
}
