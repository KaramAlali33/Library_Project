using LibraryProject.Core.DTOs;

namespace LibraryProject.Core.Interfaces.Repositories
{
    public interface IBookRepository
    {
        List<BookDto> GetAllBooks();
        BookDto? GetBookById(int id);
        List<BookDto> GetFeaturedBooks();
        List<BookDto> GetNewArrivals(int limit);
        List<BookDto> SearchBooks(string query, int? categoryId);
        int CreateBook(string title, string isbn, string description, string coverImage,
            int publicationYear, int totalCopies, int isFeatured, int categoryId, int publisherId);
        void UpdateBook(int id, string title, string isbn, string description, string coverImage,
            int publicationYear, int totalCopies, int availableCopies, int isFeatured,
            int categoryId, int publisherId);
        void DeleteBook(int id);
        void AddAuthorToBook(int bookId, int authorId);
        void ClearBookAuthors(int bookId);
        List<BookAuthorDto> GetBookAuthors(int bookId);
    }
}

