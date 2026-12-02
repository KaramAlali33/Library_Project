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
    public class LoginsController : ControllerBase
    {
        private readonly ILoginService loginService;
        public LoginsController(ILoginService _loginService) => loginService = _loginService;

        [HttpGet]
        public IActionResult GetAll()
        {
            var data = loginService.GetAllLogins();
            return Ok(ApiResponse<object>.Ok(data));
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var login = loginService.GetLoginById(id);
            if (login == null)
                return NotFound(ApiResponse.Fail($"Login with ID {id} not found."));
            return Ok(ApiResponse<object>.Ok(login));
        }

        [HttpGet("by-username")]
        public IActionResult GetByUsername([FromQuery] string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return BadRequest(ApiResponse.Fail("Username query parameter is required."));
            var login = loginService.GetLoginByUsername(username);
            if (login == null)
                return NotFound(ApiResponse.Fail($"No login found with username '{username}'."));
            return Ok(ApiResponse<object>.Ok(login));
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateLoginRequest request)
        {
            var hash = BCrypt.Net.BCrypt.HashPassword(request.Password);
            loginService.CreateLogin(request.Username, hash, request.RoleId, request.MemberId);
            return Ok(ApiResponse.Ok("Login account created successfully."));
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] UpdateLoginRequest request)
        {
            var hash = string.IsNullOrWhiteSpace(request.Password)
                ? string.Empty
                : BCrypt.Net.BCrypt.HashPassword(request.Password);
            loginService.UpdateLogin(id, request.Username, hash, request.RoleId, request.MemberId);
            return Ok(ApiResponse.Ok("Login account updated successfully."));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            loginService.DeleteLogin(id);
            return Ok(ApiResponse.Ok("Login account deleted successfully."));
        }
    }
}
