namespace LibraryProject.Core.DTOs
{
    public class DashboardStatsDto
    {
        public decimal TotalBooks { get; set; }
        public decimal AvailableCopies { get; set; }
        public decimal ActiveMembers { get; set; }
        public decimal ActiveBorrowings { get; set; }
        public decimal PendingRequests { get; set; }
        public decimal OverdueBooks { get; set; }
        public decimal TotalFinesCollected { get; set; }
        public decimal PendingFines { get; set; }
    }

    public class BorrowingChartDto
    {
        public decimal CategoryId { get; set; }
        public string CategoryName { get; set; } = null!;
        public decimal BorrowCount { get; set; }
    }

    public class PopularBookDto
    {
        public decimal BookId { get; set; }
        public string Title { get; set; } = null!;
        public string? CoverImage { get; set; }
        public string CategoryName { get; set; } = null!;
        public string AuthorsList { get; set; } = null!;
        public decimal BorrowCount { get; set; }
    }
}

