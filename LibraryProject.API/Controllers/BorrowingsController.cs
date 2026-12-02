using LibraryProject.API.Common;
using LibraryProject.API.DTOs.Requests;
using LibraryProject.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryProject.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BorrowingsController : ControllerBase
    {
        private readonly IBorrowingService borrowingService;
        public BorrowingsController(IBorrowingService _borrowingService) => borrowingService = _borrowingService;

        // ── Admin queries ──────────────────────────────────────────

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAll()
            => Ok(ApiResponse<object>.Ok(borrowingService.GetAllBorrowings()));

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Member")]
        public IActionResult GetById(int id)
        {
            var borrowing = borrowingService.GetBorrowingById(id);
            if (borrowing == null)
                return NotFound(ApiResponse.Fail($"Borrowing record with ID {id} not found."));
            return Ok(ApiResponse<object>.Ok(borrowing));
        }

        [HttpGet("member/{memberId}")]
        [Authorize(Roles = "Admin,Member")]
        public IActionResult GetByMember(int memberId)
            => Ok(ApiResponse<object>.Ok(borrowingService.GetBorrowingsByMemberId(memberId)));

        [HttpGet("active")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetActive()
            => Ok(ApiResponse<object>.Ok(borrowingService.GetActiveBorrowings()));

        [HttpGet("overdue")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetOverdue()
            => Ok(ApiResponse<object>.Ok(borrowingService.GetOverdueBorrowings()));

        // ── Member actions ─────────────────────────────────────────

        [HttpPost("request")]
        [Authorize(Roles = "Admin,Member")]
        public IActionResult RequestBorrowing([FromBody] RequestBorrowingRequest request)
        {
            var id = borrowingService.RequestBorrowing(request.MemberId, request.BookId, request.Notes);
            return Ok(ApiResponse<object>.Ok(new { borrowingId = id }, "Borrowing request submitted successfully."));
        }

        [HttpPut("{id}/cancel")]
        [Authorize(Roles = "Admin,Member")]
        public IActionResult Cancel(int id, [FromBody] CancelBorrowingRequest request)
        {
            borrowingService.CancelBorrowing(id, request.MemberId);
            return Ok(ApiResponse.Ok("Borrowing request cancelled."));
        }

        [HttpPut("{id}/pay-fine")]
        [Authorize(Roles = "Admin,Member")]
        public IActionResult PayFine(int id)
        {
            borrowingService.PayFine(id);
            return Ok(ApiResponse.Ok("Fine paid successfully."));
        }

        // ── Admin actions ──────────────────────────────────────────

        [HttpPut("{id}/approve")]
        [Authorize(Roles = "Admin")]
        public IActionResult Approve(int id, [FromBody] ApproveBorrowingRequest request)
        {
            borrowingService.ApproveBorrowing(id, request.AdminId);
            return Ok(ApiResponse.Ok("Borrowing request approved."));
        }

        [HttpPut("{id}/borrow")]
        [Authorize(Roles = "Admin")]
        public IActionResult Borrow(int id, [FromBody] BorrowBookRequest request)
        {
            borrowingService.BorrowBook(id, request.AdminId);
            return Ok(ApiResponse.Ok("Book handed out successfully. Borrowing started."));
        }

        [HttpPut("{id}/return")]
        [Authorize(Roles = "Admin")]
        public IActionResult Return(int id, [FromBody] ReturnBookRequest request)
        {
            borrowingService.ReturnBook(id, request.Notes);
            return Ok(ApiResponse.Ok("Book returned successfully."));
        }

        [HttpPut("{id}/reject")]
        [Authorize(Roles = "Admin")]
        public IActionResult Reject(int id, [FromBody] RejectBorrowingRequest request)
        {
            borrowingService.RejectBorrowing(id, request.AdminId, request.Notes);
            return Ok(ApiResponse.Ok("Borrowing request rejected."));
        }
    }
}
