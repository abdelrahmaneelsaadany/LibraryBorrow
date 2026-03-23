using LibraryBorrow.DTO;
using LibraryBorrow.Models;
using LibraryBorrow.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Mvc;

namespace LibraryBorrow.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookBorrowController : ControllerBase
    {
        private readonly IBorrowRecordServic _borrowRecordServic;

        public BookBorrowController(IBorrowRecordServic borrowRecordServic)
        {
            _borrowRecordServic = borrowRecordServic;
        }


        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllRecordsAsync()
        {
            var records = await _borrowRecordServic.GetAllBorrowRecordsAsync();
            return Ok(records);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Member")]
        public async Task<IActionResult> GetReocordById(int id)
        {
            var record = await _borrowRecordServic.GetBorrowRecordByIdAsync(id);

            if (record == null)
            {
                return NotFound($"The Record With The id {id} Not Found");
            }

            return Ok(record);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Member")]
        public async Task<IActionResult> CreateRecord([FromBody] CreateBorrowRecordDto dto)
        {
            // memberId من JWT
            var memberIdClaim = User.FindFirst("memberId")?.Value;
            if (string.IsNullOrEmpty(memberIdClaim))
                return Unauthorized("MemberId not found in token.");

            int memberId = int.Parse(memberIdClaim);

            var record = await _borrowRecordServic.CreateBorrowRecordAsync(memberId, dto);
            if (record == null)
                return BadRequest("Something went wrong");

            return Ok(record);
        }


        [HttpPut("return")]
        [Authorize(Roles = "Member,Admin")]
        public async Task<IActionResult> ReturnBook([FromBody] RetrunRecordDto dto)
        {
            // memberId يجي من الـ JWT
            var memberIdClaim = User.FindFirst("MemberId")?.Value;
            if (string.IsNullOrEmpty(memberIdClaim))
                return Unauthorized("MemberId not found in token.");

            int memberId = int.Parse(memberIdClaim);

            var result = await _borrowRecordServic.ReturnBookByBookAsync(memberId, dto.BookId, DateTime.Now);
            return Ok(result);
        }


        [HttpGet("myRecords")]
        [Authorize(Roles = "Member,Admin")]
        public async Task<IActionResult> GetBorrowRecordsByMemberIdAsync()
        {
            // memberId يجي من التوكن
            var memberIdClaim = User.FindFirst("memberId")?.Value;
            if (string.IsNullOrEmpty(memberIdClaim))
                return Unauthorized("MemberId not found in token.");

            int memberId = int.Parse(memberIdClaim);

            var records = await _borrowRecordServic.GetBorrowRecordsByMemberIdAsync(memberId);
            if (records == null)
                return NotFound($"There are no records for this member.");

            return Ok(records);
        }

        [HttpGet("BookRecord/{bookId}")]
        [Authorize(Roles = "Admin,Member")]
        public async Task<IActionResult> GetBorrowRecordsByBookIdAsync(int bookId)
        {
            var records = await _borrowRecordServic.GetBorrowRecordsByBookIdAsync(bookId);

            if (records == null)
            {
                return NotFound($"There Is No Records With This BookId {bookId}");
            }

            return Ok(records ?? new List<BorrowRecordDto>());
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteBorrowRecordAsync(int id)
        {
            var record = await _borrowRecordServic.GetBorrowRecordByIdAsync(id);

            if (record == null)
            {
                return NotFound($"The Record With The id {id} Not Found");
            }

            await _borrowRecordServic.DeleteBorrowRecordAsync(id);

            return Ok("Record Is Deleted");
        }

    }
}
