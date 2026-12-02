namespace LibraryProject.Core.DTOs
{
    public class BorrowingDto
    {
        public decimal BorrowingId { get; set; }
        public decimal MemberId { get; set; }
        public string MemberName { get; set; } = null!;
        public string MemberEmail { get; set; } = null!;
        public string? MemberPhone { get; set; }
        public decimal BookId { get; set; }
        public string BookTitle { get; set; } = null!;
        public string? CoverImage { get; set; }
        public decimal RuleId { get; set; }
        public decimal? ApprovedBy { get; set; }
        public string? ApprovedByUser { get; set; }
        public DateTime RequestDate { get; set; }
        public DateTime? BorrowDate { get; set; }
        public DateTime ExpectedReturnDate { get; set; }
        public DateTime? ActualReturnDate { get; set; }
        public string Status { get; set; } = null!;
        public string OriginalStatus { get; set; } = null!;
        public string CurrentStatus { get; set; } = null!;
        public decimal CurrentFine { get; set; }
        public decimal FineAmount { get; set; }
        public string FineStatus { get; set; } = null!;
        public DateTime? PaidAt { get; set; }
        public string? Notes { get; set; }
    }
}

