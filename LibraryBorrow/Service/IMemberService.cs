using LibraryBorrow.DTO;
using LibraryBorrow.DTO.LibraryBorrow.DTO;

namespace LibraryBorrow.Service
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberDto>> GetAllMembersAsync();

        Task<MemberDto?> GetMemberByIdAsync(int id);

        Task<MemberDto> CreateMemberAsync(CreateMemberDto dto, string identityUserId);

        Task<MemberDto> UpdateMemberByIdAsync(int id, UpdateMemberDto member);

        Task<bool> DeleteMemberAsync(int id);
    }
}
