using System.Runtime.CompilerServices;
using LibraryBorrow.DTO;
using LibraryBorrow.DTO.LibraryBorrow.DTO;
using LibraryBorrow.Models;
using LibraryBorrow.Repository;
using Microsoft.AspNetCore.Identity;

namespace LibraryBorrow.Service
{
    public class MemberService : IMemberService

    {
        private readonly IMemberRepository _repository;

        private readonly UserManager<IdentityUser> _userManager;
        public MemberService(IMemberRepository repository, UserManager<IdentityUser> userManager)
        {
            _repository = repository;
            _userManager = userManager;

        }

        public async Task<IEnumerable<MemberDto>> GetAllMembersAsync()
        {
            var members = await _repository.GetAllMembersAsync();
            if (members == null)
            {
                throw new Exception("There Is No Members ");
            }

            return members.Select(x => new MemberDto
            {
                MemberId = x.Id,
                IdentityUserId = x.IdentityUserId,
                UserName = x.Name,
                Email = x.Email,
                Fines = x.Fines,
                BorrowRecords = x.BorrowRecords != null
                        ? x.BorrowRecords.Select(r => new BorrowRecordDto
                        {
                            Id = r.Id,
                            BookId = r.BookId,
                            MemberId = r.MemberId,
                            BorrowDate = r.BorrowDate,
                            DueDate = r.DueDate,
                            ReturnDate = r.ReturnDate,
                            Fine = r.Fine
                        }).ToList()
                        : new List<BorrowRecordDto>(),

            }).ToList();
        }

        public async Task<MemberDto?> GetMemberByIdAsync(int id)
        {
            var member = await _repository.GetMemberByIdAsync(id);
            if (member == null)
            {
                throw new Exception($"The member with this Id : {id} Not Found");
            }

            return new MemberDto
            {
                MemberId = member.Id,
                IdentityUserId = member.IdentityUserId,
                UserName = member.Name,
                Email = member.Email,
                Fines = member.Fines,
                BorrowRecords = member.BorrowRecords != null
             ? member.BorrowRecords.Select(r => new BorrowRecordDto
             {
                 Id = r.Id,
                 BookId = r.BookId,
                 MemberId = r.MemberId,
                 BorrowDate = r.BorrowDate,
                 DueDate = r.DueDate,
                 ReturnDate = r.ReturnDate,
                 Fine = r.Fine
             }).ToList() : new List<BorrowRecordDto>(),
            };
        }
        public async Task<MemberDto> CreateMemberAsync(CreateMemberDto dto, string identityUserId)
        {
            var member = new Member
            {
                Name = dto.Name,
                Email = dto.Email,
                Fines = dto.Fines,
                IdentityUserId = identityUserId // To Connect with AspUsers 
            };

            var createdMember = await _repository.CreateMember(member);

            return new MemberDto
            {
                MemberId = createdMember.Id,
                IdentityUserId = createdMember.IdentityUserId ?? "",
                UserName = createdMember.Name,
                Email = createdMember.Email,
                Fines = createdMember.Fines,
                BorrowRecords = new List<BorrowRecordDto>()
            };
        }

        public async Task<MemberDto> UpdateMemberByIdAsync(int id, UpdateMemberDto member)
        {
            var memberFromDB = await _repository.GetMemberByIdAsync(id);

            if (memberFromDB == null)
            {
                throw new Exception($"The member with this Id : {id} Not Found");
            }

            if (!string.IsNullOrEmpty(memberFromDB.IdentityUserId))
            {
                var identityUser = await _userManager.FindByIdAsync(memberFromDB.IdentityUserId);
                if (identityUser != null)
                {
                    identityUser.UserName = member.UserName;
                    identityUser.Email = member.Email;

                    var result = await _userManager.UpdateAsync(identityUser);
                    if (!result.Succeeded)
                    {
                        var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                        throw new Exception($"Failed to update IdentityUser: {errors}");
                    }
                }
            }

            memberFromDB.Name = member.UserName;
            memberFromDB.Email = member.Email;
            var updatedMember = await _repository.UpdateMemberAsync(memberFromDB);


            return new MemberDto
            {
                MemberId = updatedMember.Id,
                IdentityUserId = updatedMember.IdentityUserId,
                UserName = updatedMember.Name,
                Email = updatedMember.Email,
                Fines = updatedMember.Fines,
                BorrowRecords = updatedMember?.BorrowRecords?.Select(x => new BorrowRecordDto
                {
                    MemberId = x.MemberId,
                    BookId = x.BookId,
                    BorrowDate = x.BorrowDate,
                    DueDate = x.DueDate,
                    ReturnDate = x.ReturnDate,
                    Fine = x.Fine,
                }).ToList()
            };

        }

        public async Task<bool> DeleteMemberAsync(int id)
        {
            var member = await _repository.GetMemberByIdAsync(id);
            if (member == null)
            {
                throw new Exception($"The member with this Id : {id} Not Found");
            }
            await _repository.DeleteMemberAsync(id);
            return true;
        }
    }
}
