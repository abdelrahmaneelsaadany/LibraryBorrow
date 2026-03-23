using LibraryBorrow.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace LibraryBorrow.Repository
{
    public class RecordBorrowRepository : IBorrowRecordRepository
    {
        private readonly ApplicationContext _context;

        public RecordBorrowRepository(ApplicationContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BorrowRecord>> GetAllRecordsAsync()
        {
            return await _context.BorrowRecords.Include(x => x.Member).Include(y => y.Book).ToListAsync();
        }

        public async Task<BorrowRecord?> GetRecordByIdAsync(int id)
        {

            return await _context.BorrowRecords
                .Include(b => b.Member)
                .Include(y => y.Book)
                .FirstOrDefaultAsync(b => b.Id == id);
        }
        public async Task<IEnumerable<BorrowRecord>> GetBorrowRecordsByMemberIdAsync(int memberId)
        {
            return await _context.BorrowRecords
                .Include(r => r.Member)
                .Include(r => r.Book)
                .Where(x => x.MemberId == memberId)
                .ToListAsync();

        }
        public async Task<IEnumerable<BorrowRecord>> GetBorrowRecordsByBookIdAsync(int bookId)
        {
            return await _context.BorrowRecords
                .Include(r => r.Book)
                .Include(r => r.Member)
                .Where(r => r.BookId == bookId)
                .ToListAsync();
        }
        public async Task<BorrowRecord> CreateRecordAsync(BorrowRecord record)
        {
            await _context.BorrowRecords.AddAsync(record);
            await _context.SaveChangesAsync();
            return record;
        }

        public async Task<BorrowRecord?> UpdateRecordAsync(BorrowRecord record)
        {
            var existing = await _context.BorrowRecords.FindAsync(record.Id);
            if (existing == null) return null;

            _context.Entry(existing).CurrentValues.SetValues(record); // هتبدل قيم ال existing ب قيم ال record
            await _context.SaveChangesAsync();
            return existing;
        }


        public async Task<bool> DeleteRecordAsync(int id)
        {
            var record = await _context.BorrowRecords.FindAsync(id);

            if (record != null)
            {
                _context.BorrowRecords.Remove(record);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}
