using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using LibraryBorrow.DTO;
using LibraryBorrow.DTO.LibraryBorrow.DTO;
using LibraryBorrow.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryBorrow.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MemberController : ControllerBase
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Member")]
        public async Task<IActionResult> GetAllMembersAsync()
        {
            var members = await _memberService.GetAllMembersAsync();

            return Ok(members);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Member")]
        public async Task<IActionResult> GetMemberById(int id)
        {
            var member = await _memberService.GetMemberByIdAsync(id);
            if (member == null)
                return NotFound($"The Member With This ID {id} Not Found");

            return Ok(member);
        }



        [Authorize(Roles = "Member,Admin")]
        [HttpGet("my-profile")]
        public async Task<ActionResult<MemberDto>> GetMyProfile()
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

            if (identityUserId == null)
                return Unauthorized("No user ID found in token");

            var members = await _memberService.GetAllMembersAsync();
            var member = members.FirstOrDefault(m => m.IdentityUserId == identityUserId);

            if (member == null)
                return NotFound($"No member found for IdentityUserId {identityUserId}");

            return Ok(member);
        }


        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Member")]
        public async Task<IActionResult> UpdateMember(int id, [FromBody] UpdateMemberDto dto)
        {
            var member = await _memberService.GetMemberByIdAsync(id);

            if (member == null)
            {
                return NotFound($"The Member With This ID {id} Not Found");

            }

            var updatedmember = await _memberService.UpdateMemberByIdAsync(id, dto);
            return Ok(updatedmember);

        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteMember(int id)
        {
            var member = await _memberService.GetMemberByIdAsync(id);
            if (member == null)
            {
                return NotFound($"The Member With This ID {id} Not Found");
            }

            await _memberService.DeleteMemberAsync(id);
            return Ok("The Member Is Deleted");
        }


    }
}
