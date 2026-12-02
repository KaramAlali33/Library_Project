using System.ComponentModel.DataAnnotations;

namespace LibraryProject.API.DTOs.Requests
{
    // ─── Role ───────────────────────────────────────────────────
    public class CreateRoleRequest
    {
        [Required(ErrorMessage = "Role name is required.")]
        [StringLength(50, ErrorMessage = "Role name cannot exceed 50 characters.")]
        public string RoleName { get; set; } = null!;
    }

    public class UpdateRoleRequest
    {
        [Required(ErrorMessage = "Role name is required.")]
        [StringLength(50, ErrorMessage = "Role name cannot exceed 50 characters.")]
        public string RoleName { get; set; } = null!;
    }

    // ─── Category ────────────────────────────────────────────────
    public class CreateCategoryRequest
    {
        [Required(ErrorMessage = "Category name is required.")]
        [StringLength(100, ErrorMessage = "Category name cannot exceed 100 characters.")]
        public string Name { get; set; } = null!;

        [StringLength(255, ErrorMessage = "Description cannot exceed 255 characters.")]
        public string Description { get; set; } = string.Empty;
    }

    public class UpdateCategoryRequest
    {
        [Required(ErrorMessage = "Category name is required.")]
        [StringLength(100, ErrorMessage = "Category name cannot exceed 100 characters.")]
        public string Name { get; set; } = null!;

        [StringLength(255, ErrorMessage = "Description cannot exceed 255 characters.")]
        public string Description { get; set; } = string.Empty;
    }

    // ─── Author ──────────────────────────────────────────────────
    public class CreateAuthorRequest
    {
        [Required(ErrorMessage = "Author name is required.")]
        [StringLength(100, ErrorMessage = "Author name cannot exceed 100 characters.")]
        public string Name { get; set; } = null!;

        [StringLength(500, ErrorMessage = "Biography cannot exceed 500 characters.")]
        public string Biography { get; set; } = string.Empty;
    }

    public class UpdateAuthorRequest
    {
        [Required(ErrorMessage = "Author name is required.")]
        [StringLength(100, ErrorMessage = "Author name cannot exceed 100 characters.")]
        public string Name { get; set; } = null!;

        [StringLength(500, ErrorMessage = "Biography cannot exceed 500 characters.")]
        public string Biography { get; set; } = string.Empty;
    }

    // ─── Publisher ───────────────────────────────────────────────
    public class CreatePublisherRequest
    {
        [Required(ErrorMessage = "Publisher name is required.")]
        [StringLength(100, ErrorMessage = "Publisher name cannot exceed 100 characters.")]
        public string Name { get; set; } = null!;

        [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters.")]
        public string Address { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "Phone cannot exceed 20 characters.")]
        public string Phone { get; set; } = string.Empty;
    }

    public class UpdatePublisherRequest
    {
        [Required(ErrorMessage = "Publisher name is required.")]
        [StringLength(100, ErrorMessage = "Publisher name cannot exceed 100 characters.")]
        public string Name { get; set; } = null!;

        [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters.")]
        public string Address { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "Phone cannot exceed 20 characters.")]
        public string Phone { get; set; } = string.Empty;
    }

    // ─── BorrowingRule ───────────────────────────────────────────
    public class CreateBorrowingRuleRequest
    {
        [Required(ErrorMessage = "Rule name is required.")]
        [StringLength(50, ErrorMessage = "Rule name cannot exceed 50 characters.")]
        public string RuleName { get; set; } = null!;

        [Range(1, 365, ErrorMessage = "Max borrow days must be between 1 and 365.")]
        public decimal MaxBorrowDays { get; set; }

        [Range(1, 50, ErrorMessage = "Max books per member must be between 1 and 50.")]
        public decimal MaxBooksPerMember { get; set; }

        [Range(0, 1000, ErrorMessage = "Fine per day must be between 0 and 1000.")]
        public decimal FinePerDay { get; set; }

        [Range(0, 1, ErrorMessage = "IsActive must be 0 or 1.")]
        public int IsActive { get; set; }
    }

    public class UpdateBorrowingRuleRequest
    {
        [Required(ErrorMessage = "Rule name is required.")]
        [StringLength(50, ErrorMessage = "Rule name cannot exceed 50 characters.")]
        public string RuleName { get; set; } = null!;

        [Range(1, 365, ErrorMessage = "Max borrow days must be between 1 and 365.")]
        public decimal MaxBorrowDays { get; set; }

        [Range(1, 50, ErrorMessage = "Max books per member must be between 1 and 50.")]
        public decimal MaxBooksPerMember { get; set; }

        [Range(0, 1000, ErrorMessage = "Fine per day must be between 0 and 1000.")]
        public decimal FinePerDay { get; set; }

        [Range(0, 1, ErrorMessage = "IsActive must be 0 or 1.")]
        public int IsActive { get; set; }
    }

    // ─── Member ──────────────────────────────────────────────────
    public class CreateMemberRequest
    {
        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters.")]
        public string FullName { get; set; } = null!;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
        public string Email { get; set; } = null!;

        [StringLength(20, ErrorMessage = "Phone cannot exceed 20 characters.")]
        public string Phone { get; set; } = string.Empty;

        [StringLength(250, ErrorMessage = "Address cannot exceed 250 characters.")]
        public string Address { get; set; } = string.Empty;
    }

    public class UpdateMemberRequest
    {
        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters.")]
        public string FullName { get; set; } = null!;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
        public string Email { get; set; } = null!;

        [StringLength(20, ErrorMessage = "Phone cannot exceed 20 characters.")]
        public string Phone { get; set; } = string.Empty;

        [StringLength(250, ErrorMessage = "Address cannot exceed 250 characters.")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Status is required.")]
        [RegularExpression("^(Active|Suspended|Inactive)$",
            ErrorMessage = "Status must be Active, Suspended, or Inactive.")]
        public string Status { get; set; } = "Active";
    }

    // ─── Login ───────────────────────────────────────────────────
    public class CreateLoginRequest
    {
        [Required(ErrorMessage = "Username is required.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 50 characters.")]
        public string Username { get; set; } = null!;

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "Role ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Role ID must be a positive number.")]
        public int RoleId { get; set; }

        public int? MemberId { get; set; }
    }

    public class UpdateLoginRequest
    {
        [Required(ErrorMessage = "Username is required.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 50 characters.")]
        public string Username { get; set; } = null!;

        /// <summary>Leave empty to keep the existing password.</summary>
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
        public string? Password { get; set; }

        [Required(ErrorMessage = "Role ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Role ID must be a positive number.")]
        public int RoleId { get; set; }

        public int? MemberId { get; set; }
    }

    // ─── Book ────────────────────────────────────────────────────
    public class CreateBookRequest
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "ISBN is required.")]
        [StringLength(30, ErrorMessage = "ISBN cannot exceed 30 characters.")]
        public string Isbn { get; set; } = null!;

        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
        public string Description { get; set; } = string.Empty;

        [StringLength(255, ErrorMessage = "Cover image path cannot exceed 255 characters.")]
        public string CoverImage { get; set; } = string.Empty;

        [Range(1000, 2100, ErrorMessage = "Publication year must be between 1000 and 2100.")]
        public int PublicationYear { get; set; }

        [Range(1, 10000, ErrorMessage = "Total copies must be at least 1.")]
        public int TotalCopies { get; set; } = 1;

        [Range(0, 1, ErrorMessage = "IsFeatured must be 0 or 1.")]
        public int IsFeatured { get; set; } = 0;

        [Required(ErrorMessage = "Category ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Category ID must be a positive number.")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Publisher ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Publisher ID must be a positive number.")]
        public int PublisherId { get; set; }

        public List<int> AuthorIds { get; set; } = new();
    }

    public class UpdateBookRequest
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "ISBN is required.")]
        [StringLength(30, ErrorMessage = "ISBN cannot exceed 30 characters.")]
        public string Isbn { get; set; } = null!;

        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
        public string Description { get; set; } = string.Empty;

        [StringLength(255, ErrorMessage = "Cover image path cannot exceed 255 characters.")]
        public string CoverImage { get; set; } = string.Empty;

        [Range(1000, 2100, ErrorMessage = "Publication year must be between 1000 and 2100.")]
        public int PublicationYear { get; set; }

        [Range(1, 10000, ErrorMessage = "Total copies must be at least 1.")]
        public int TotalCopies { get; set; }

        [Range(0, 10000, ErrorMessage = "Available copies cannot be negative.")]
        public int AvailableCopies { get; set; }

        [Range(0, 1, ErrorMessage = "IsFeatured must be 0 or 1.")]
        public int IsFeatured { get; set; }

        [Required(ErrorMessage = "Category ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Category ID must be a positive number.")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Publisher ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Publisher ID must be a positive number.")]
        public int PublisherId { get; set; }

        public List<int> AuthorIds { get; set; } = new();
    }

    public class AddAuthorToBookRequest
    {
        [Required(ErrorMessage = "Author ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Author ID must be a positive number.")]
        public int AuthorId { get; set; }
    }

    // ─── Borrowing ───────────────────────────────────────────────
    public class RequestBorrowingRequest
    {
        [Required(ErrorMessage = "Member ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Member ID must be a positive number.")]
        public int MemberId { get; set; }

        [Required(ErrorMessage = "Book ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Book ID must be a positive number.")]
        public int BookId { get; set; }

        [StringLength(255, ErrorMessage = "Notes cannot exceed 255 characters.")]
        public string? Notes { get; set; }
    }

    public class ApproveBorrowingRequest
    {
        [Required(ErrorMessage = "Admin ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Admin ID must be a positive number.")]
        public int AdminId { get; set; }
    }

    public class BorrowBookRequest
    {
        [Required(ErrorMessage = "Admin ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Admin ID must be a positive number.")]
        public int AdminId { get; set; }
    }

    public class ReturnBookRequest
    {
        [StringLength(255, ErrorMessage = "Notes cannot exceed 255 characters.")]
        public string? Notes { get; set; }
    }

    public class RejectBorrowingRequest
    {
        [Required(ErrorMessage = "Admin ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Admin ID must be a positive number.")]
        public int AdminId { get; set; }

        [StringLength(255, ErrorMessage = "Notes cannot exceed 255 characters.")]
        public string? Notes { get; set; }
    }

    public class CancelBorrowingRequest
    {
        [Required(ErrorMessage = "Member ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Member ID must be a positive number.")]
        public int MemberId { get; set; }
    }

    // ─── Auth ────────────────────────────────────────────────────
    public class LoginRequest
    {
        [Required(ErrorMessage = "Username is required.")]
        public string Username { get; set; } = null!;

        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; } = null!;
    }

    public class RegisterRequest
    {
        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters.")]
        public string FullName { get; set; } = null!;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
        public string Email { get; set; } = null!;

        [StringLength(20, ErrorMessage = "Phone cannot exceed 20 characters.")]
        public string Phone { get; set; } = string.Empty;

        [StringLength(250, ErrorMessage = "Address cannot exceed 250 characters.")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Username is required.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 50 characters.")]
        public string Username { get; set; } = null!;

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
        public string Password { get; set; } = null!;
    }
}
