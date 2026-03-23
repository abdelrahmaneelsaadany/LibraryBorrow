using LibraryBorrow.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryBorrow.Repository
{
    public class MemberRepository : IMemberRepository
    {
        private readonly ApplicationContext _context;

        public MemberRepository(ApplicationContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Member>> GetAllMembersAsync()
        {
            return await _context.Members.Include(m => m.BorrowRecords).ToListAsync();
        }

        public async Task<Member?> GetMemberByIdAsync(int id)
        {
            return await _context.Members.Include(m => m.BorrowRecords).FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Member> GetMemberByUserIdAsync(string identityUserId)
        {
            return await _context.Members.FirstOrDefaultAsync(m => m.IdentityUserId == identityUserId);
        }

        public async Task<Member> CreateMember(Member member)
        {
            _context.Members.Add(member);
            await _context.SaveChangesAsync();
            return member;
        }

        public async Task<Member?> UpdateMemberAsync(Member member)
        {
            var existing = await _context.Members.FindAsync(member.Id);
            if (existing == null) return null;

            _context.Entry(existing).CurrentValues.SetValues(member);
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteMemberAsync(int id)
        {
            var member = await _context.Members.FindAsync(id);
            if (member == null) return false;

            _context.Members.Remove(member);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
