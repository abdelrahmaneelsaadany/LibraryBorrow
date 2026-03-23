using System.Formats.Asn1;
using System.Net;
using System.Security.Cryptography.Xml;
using LibraryBorrow.DTO;
using LibraryBorrow.Models;
using LibraryBorrow.Repository;

namespace LibraryBorrow.Service
{
    public class BorrowRecordService : IBorrowRecordServic
    {
        private readonly IBorrowRecordRepository _repository;
        private readonly IBookRepository _bookRepository;
        public BorrowRecordService(IBorrowRecordRepository repository, IBookRepository bookRepository)
        {
            _repository = repository;
            _bookRepository = bookRepository;
        }

        public async Task<BorrowRecordDto> CreateBorrowRecordAsync(int memberId, CreateBorrowRecordDto dto)
        {
            // جلب الكتاب
            var book = await _bookRepository.GetBookByIdAsync(dto.BookId);
            if (book == null) throw new Exception("This Book is Not Found");
            if (!book.isAvailable) throw new Exception("This Book is Not Available");

            // إنشاء record
            var record = new BorrowRecord
            {
                MemberId = memberId,    // ✅ من التوكن
                BookId = dto.BookId,
                BorrowDate = DateTime.Now,
                DueDate = dto.DueDate,
                Fine = 0
            };

            book.isAvailable = false;
            await _bookRepository.UpdateBookAsync(book);
            await _repository.CreateRecordAsync(record);

            return new BorrowRecordDto
            {
                Id = record.Id,
                MemberId = record.MemberId,
                BookId = record.BookId,
                BorrowDate = record.BorrowDate,
                DueDate = record.DueDate,
                ReturnDate = record.ReturnDate,
                Fine = record.Fine
            };
        }


        public async Task<BorrowRecordDto> ReturnBookByBookAsync(int memberId, int bookId, DateTime actualReturnDate)
        {
            var records = await _repository.GetBorrowRecordsByMemberIdAsync(memberId);
            var record = records
                .Where(r => r.BookId == bookId && r.ReturnDate == null)
                .OrderByDescending(r => r.BorrowDate)
                .FirstOrDefault();

            if (record == null)
                throw new Exception("No borrow record found for this book and member.");

            record.ReturnDate = actualReturnDate;

            if (actualReturnDate > record.DueDate)
                record.Fine = (actualReturnDate - record.DueDate).Days * 10;

            var book = await _bookRepository.GetBookByIdAsync(bookId);
            if (book != null)
                book.isAvailable = true;

            await _bookRepository.UpdateBookAsync(book);
            await _repository.UpdateRecordAsync(record);

            return new BorrowRecordDto
            {
                Id = record.Id,
                MemberId = record.MemberId,
                BookId = record.BookId,
                BorrowDate = record.BorrowDate,
                DueDate = record.DueDate,
                ReturnDate = record.ReturnDate,
                Fine = record.Fine
            };
        }

        public async Task<IEnumerable<BorrowRecordDto>> GetAllBorrowRecordsAsync()
        {
            var records = await _repository.GetAllRecordsAsync();
            if (records == null || !records.Any())
                return Enumerable.Empty<BorrowRecordDto>();

            return records.Select(r => new BorrowRecordDto
            {
                Id = r.Id,
                MemberId = r.MemberId,
                BookId = r.BookId,
                BorrowDate = r.BorrowDate,
                DueDate = r.DueDate,
                ReturnDate = r.ReturnDate,
                Fine = r.Fine,

            }).ToList();

        }
        public async Task<BorrowRecordDto?> GetBorrowRecordByIdAsync(int id)
        {
            var record = await _repository.GetRecordByIdAsync(id);

            if (record == null)
            {
                throw new Exception($"There Is No Record with this Id : {id}");
            }

            return new BorrowRecordDto
            {
                Id = record.Id,
                MemberId = record.MemberId,
                BookId = record.BookId,
                ReturnDate = record.ReturnDate,
                DueDate = record.DueDate,
                BorrowDate = record.BorrowDate,
                Fine = record.Fine
            };
        }

        public async Task<IEnumerable<BorrowRecordDto>> GetBorrowRecordsByMemberIdAsync(int memberId)
        {
            var records = await _repository.GetBorrowRecordsByMemberIdAsync(memberId);
            if (records == null || !records.Any())
                return Enumerable.Empty<BorrowRecordDto>();

            return records.Select(r => new BorrowRecordDto
            {
                Id = r.Id,
                MemberId = r.MemberId,
                BookId = r.BookId,
                ReturnDate = r.ReturnDate,
                DueDate = r.DueDate,
                BorrowDate = r.BorrowDate,
                Fine = r.Fine
            }).ToList();
        }

        public async Task<IEnumerable<BorrowRecordDto>> GetBorrowRecordsByBookIdAsync(int bookId)
        {
            var records = await _repository.GetBorrowRecordsByBookIdAsync(bookId);
            if (records == null || !records.Any())
                return Enumerable.Empty<BorrowRecordDto>();

            return records.Select(r => new BorrowRecordDto
            {
                MemberId = r.MemberId,
                BookId = r.BookId,
                ReturnDate = r.ReturnDate,
                DueDate = r.DueDate,
                BorrowDate = r.BorrowDate,
                Fine = r.Fine

            }).ToList();
        }

        public async Task<bool> DeleteBorrowRecordAsync(int id)
        {
            var record = await _repository.GetRecordByIdAsync(id);

            if (record == null)
            {
                throw new Exception($"There Is No Records With This BookId {id}");
            }

            var book = await _bookRepository.GetBookByIdAsync(record.BookId);

            if (book != null)
            {
                book.isAvailable = true;
                await _bookRepository.UpdateBookAsync(book);
            }

            await _repository.DeleteRecordAsync(id);
            return true;
        }

    }
}
