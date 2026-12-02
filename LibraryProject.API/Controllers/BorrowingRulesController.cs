using LibraryProject.API.Common;
using LibraryProject.API.DTOs.Requests;
using LibraryProject.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryProject.API.Controllers
{
    [ApiController]
    [Route("api/borrowing-rules")]
    public class BorrowingRulesController : ControllerBase
    {
        private readonly IBorrowingRuleService borrowingRuleService;
        public BorrowingRulesController(IBorrowingRuleService _service) => borrowingRuleService = _service;

        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetAll()
        {
            var data = borrowingRuleService.GetAllRules();
            return Ok(ApiResponse<object>.Ok(data));
        }

        [HttpGet("active")]
        [AllowAnonymous]
        public IActionResult GetActive()
        {
            var rule = borrowingRuleService.GetActiveRule();
            if (rule == null)
                return NotFound(ApiResponse.Fail("No active borrowing rule found."));
            return Ok(ApiResponse<object>.Ok(rule));
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public IActionResult GetById(int id)
        {
            var rule = borrowingRuleService.GetRuleById(id);
            if (rule == null)
                return NotFound(ApiResponse.Fail($"Borrowing rule with ID {id} not found."));
            return Ok(ApiResponse<object>.Ok(rule));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Create([FromBody] CreateBorrowingRuleRequest request)
        {
            borrowingRuleService.CreateRule(
                request.RuleName, request.MaxBorrowDays,
                request.MaxBooksPerMember, request.FinePerDay, request.IsActive);
            return Ok(ApiResponse.Ok("Borrowing rule created successfully."));
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Update(int id, [FromBody] UpdateBorrowingRuleRequest request)
        {
            borrowingRuleService.UpdateRule(
                id, request.RuleName, request.MaxBorrowDays,
                request.MaxBooksPerMember, request.FinePerDay, request.IsActive);
            return Ok(ApiResponse.Ok("Borrowing rule updated successfully."));
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            borrowingRuleService.DeleteRule(id);
            return Ok(ApiResponse.Ok("Borrowing rule deleted successfully."));
        }
    }
}
