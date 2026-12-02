namespace LibraryProject.Core.DTOs
{
    public class LoginDto
    {
        public decimal LoginId { get; set; }
        public string Username { get; set; } = null!;
        public string? PasswordHash { get; set; }
        public decimal RoleId { get; set; }
        public string RoleName { get; set; } = null!;
        public decimal? MemberId { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? MemberStatus { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

