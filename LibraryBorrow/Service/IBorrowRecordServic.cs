using LibraryBorrow.DTO;
using LibraryBorrow.Models;

namespace LibraryBorrow.Service
{
    public interface IBorrowRecordServic
    {
        Task<BorrowRecordDto> CreateBorrowRecordAsync(int memberId, CreateBorrowRecordDto dto);

        Task<BorrowRecordDto> ReturnBookByBookAsync(int memberId, int bookId, DateTime actualReturnDate);
        Task<IEnumerable<BorrowRecordDto>> GetAllBorrowRecordsAsync();


        Task<BorrowRecordDto?> GetBorrowRecordByIdAsync(int id);


        Task<IEnumerable<BorrowRecordDto>> GetBorrowRecordsByMemberIdAsync(int memberId);


        Task<IEnumerable<BorrowRecordDto>> GetBorrowRecordsByBookIdAsync(int bookId);


        Task<bool> DeleteBorrowRecordAsync(int id);
    }
}
