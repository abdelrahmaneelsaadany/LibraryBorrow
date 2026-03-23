using LibraryBorrow.DTO;
using LibraryBorrow.Models;

namespace LibraryBorrow.Repository
{
    public interface IBorrowRecordRepository
    {
        Task<IEnumerable<BorrowRecord>> GetAllRecordsAsync();

        Task<BorrowRecord?> GetRecordByIdAsync(int id);
        Task<IEnumerable<BorrowRecord>> GetBorrowRecordsByMemberIdAsync(int memberId);

        Task<IEnumerable<BorrowRecord>> GetBorrowRecordsByBookIdAsync(int bookId);
        Task<BorrowRecord> CreateRecordAsync(BorrowRecord record);

        Task<BorrowRecord?> UpdateRecordAsync(BorrowRecord record);

        Task<bool> DeleteRecordAsync(int id);
    }
}
