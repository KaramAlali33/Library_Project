using LibraryProject.API.Common;
using LibraryProject.API.DTOs.Requests;
using LibraryProject.API.Services;
using LibraryProject.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryProject.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ILoginService loginService;
        private readonly IMemberService memberService;
        private readonly IRoleService roleService;
        private readonly JwtTokenService jwtTokenService;

        public AuthController(
            ILoginService _loginService,
            IMemberService _memberService,
            IRoleService _roleService,
            JwtTokenService _jwtTokenService)
        {
            loginService    = _loginService;
            memberService   = _memberService;
            roleService     = _roleService;
            jwtTokenService = _jwtTokenService;
        }

        /// <summary>POST /api/auth/login — returns a JWT Bearer token.</summary>
        [HttpPost("login")]
        [AllowAnonymous]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            // 1. Fetch user record (includes PasswordHash + RoleName + MemberId)
            var user = loginService.AuthenticateUser(request.Username);
            if (user == null)
                return Unauthorized(ApiResponse.Fail("Invalid username or password."));

            // 2. Verify BCrypt hash (fallback to plain-text for legacy accounts)
            bool valid;
            try   { valid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash); }
            catch { valid = request.Password == user.PasswordHash; }

            if (!valid)
                return Unauthorized(ApiResponse.Fail("Invalid username or password."));

            // 3. Check member status (if linked to a member account)
            if (!string.IsNullOrEmpty(user.MemberStatus) && user.MemberStatus != "Active")
                return Unauthorized(ApiResponse.Fail("Your account is inactive. Please contact the library."));

            // 4. Generate JWT
            var token = jwtTokenService.GenerateToken(user);

            return Ok(ApiResponse<object>.Ok(new
            {
                token,
                tokenType = "Bearer",
                role      = user.RoleName,
                roleId    = user.RoleId,
                memberId  = user.MemberId,
                username  = user.Username,
                fullName  = user.FullName
            }, "Login successful."));
        }

        /// <summary>POST /api/auth/register — public self-registration for new library members.</summary>
        [HttpPost("register")]
        [AllowAnonymous]
        public IActionResult Register([FromBody] RegisterRequest request)
        {
            // 1. Check if username is already taken
            var existingLogin = loginService.GetLoginByUsername(request.Username);
            if (existingLogin != null)
                return Conflict(ApiResponse.Fail($"Username '{request.Username}' is already taken."));

            // 2. Check if email is already registered
            var existingMember = memberService.GetMemberByEmail(request.Email);
            if (existingMember != null)
                return Conflict(ApiResponse.Fail($"A member with email '{request.Email}' already exists."));

            // 3. Determine Member role ID (look up 'Member' role or default to 2)
            var roles = roleService.GetAllRoles();
            var memberRole = roles.FirstOrDefault(r =>
                string.Equals(r.RoleName, "Member", StringComparison.OrdinalIgnoreCase))
                ?? roles.FirstOrDefault(r => !string.Equals(r.RoleName, "Admin", StringComparison.OrdinalIgnoreCase));

            int roleId = memberRole != null ? (int)memberRole.RoleId : 2;

            // 4. Create Member record in DB
            var memberId = memberService.CreateMember(
                request.FullName, request.Email, request.Phone, request.Address);

            // 5. Hash password and create Login record linked to Member
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
            loginService.CreateLogin(request.Username, passwordHash, roleId, memberId);

            // 6. Automatically authenticate and return token
            var createdUser = loginService.AuthenticateUser(request.Username);
            var token = createdUser != null ? jwtTokenService.GenerateToken(createdUser) : null;

            return Ok(ApiResponse<object>.Ok(new
            {
                memberId,
                username = request.Username,
                role     = memberRole?.RoleName ?? "Member",
                token
            }, "Account registered successfully."));
        }

        /// <summary>GET /api/auth/me — returns current user info from token claims.</summary>
        [HttpGet("me")]
        [Authorize]
        public IActionResult Me()
        {
            var username = User.Identity?.Name;
            var role     = User.Claims.FirstOrDefault(c => c.Type == "roleName")?.Value;
            var memberId = User.Claims.FirstOrDefault(c => c.Type == "memberId")?.Value;

            return Ok(ApiResponse<object>.Ok(new { username, role, memberId }));
        }
    }
}
