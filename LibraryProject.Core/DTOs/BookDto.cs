namespace LibraryProject.Core.DTOs
{
    public class BookDto
    {
        public decimal BookId { get; set; }
        public string Title { get; set; } = null!;
        public string Isbn { get; set; } = null!;
        public string? Description { get; set; }
        public string? CoverImage { get; set; }
        public decimal? PublicationYear { get; set; }
        public decimal TotalCopies { get; set; }
        public decimal AvailableCopies { get; set; }
        public decimal? IsFeatured { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal CategoryId { get; set; }
        public string CategoryName { get; set; } = null!;
        public decimal PublisherId { get; set; }
        public string PublisherName { get; set; } = null!;
        public string AuthorsList { get; set; } = null!;
    }

    public class BookAuthorDto
    {
        public decimal AuthorId { get; set; }
        public string AuthorName { get; set; } = null!;
        public string Name => AuthorName;
        public string? Biography { get; set; }
    }
}

