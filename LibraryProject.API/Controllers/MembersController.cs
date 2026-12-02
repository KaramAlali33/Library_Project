using LibraryProject.API.Common;
using LibraryProject.API.DTOs.Requests;
using LibraryProject.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryProject.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class MembersController : ControllerBase
    {
        private readonly IMemberService memberService;
        public MembersController(IMemberService _memberService) => memberService = _memberService;

        [HttpGet]
        public IActionResult GetAll()
        {
            var data = memberService.GetAllMembers();
            return Ok(ApiResponse<object>.Ok(data));
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var member = memberService.GetMemberById(id);
            if (member == null)
                return NotFound(ApiResponse.Fail($"Member with ID {id} not found."));
            return Ok(ApiResponse<object>.Ok(member));
        }

        [HttpGet("by-email")]
        public IActionResult GetByEmail([FromQuery] string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return BadRequest(ApiResponse.Fail("Email query parameter is required."));
            var member = memberService.GetMemberByEmail(email);
            if (member == null)
                return NotFound(ApiResponse.Fail($"No member found with email '{email}'."));
            return Ok(ApiResponse<object>.Ok(member));
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateMemberRequest request)
        {
            var newId = memberService.CreateMember(
                request.FullName, request.Email, request.Phone, request.Address);
            return Ok(ApiResponse<object>.Ok(new { memberId = newId }, "Member created successfully."));
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] UpdateMemberRequest request)
        {
            memberService.UpdateMember(id, request.FullName, request.Email,
                request.Phone, request.Address, request.Status);
            return Ok(ApiResponse.Ok("Member updated successfully."));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            memberService.DeleteMember(id);
            return Ok(ApiResponse.Ok("Member deleted successfully."));
        }
    }
}
