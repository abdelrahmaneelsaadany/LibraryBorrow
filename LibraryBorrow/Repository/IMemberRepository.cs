using LibraryBorrow.Models;

namespace LibraryBorrow.Repository
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMembersAsync();
        Task<Member?> GetMemberByIdAsync(int id);
        Task<Member> GetMemberByUserIdAsync(string identityUserId);

        Task<Member> CreateMember(Member member);
        Task<Member?> UpdateMemberAsync(Member member);
        Task<bool> DeleteMemberAsync(int id);
    }
}
