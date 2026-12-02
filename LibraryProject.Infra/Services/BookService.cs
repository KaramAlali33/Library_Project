using LibraryProject.Core.DTOs;
using LibraryProject.Core.Interfaces.Repositories;
using LibraryProject.Core.Interfaces.Services;

namespace LibraryProject.Core.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository bookRepository;

        public BookService(IBookRepository _bookRepository)
        {
            bookRepository = _bookRepository;
        }

        public List<BookDto> GetAllBooks() => bookRepository.GetAllBooks();

        public BookDto? GetBookById(int id) => bookRepository.GetBookById(id);

        public List<BookDto> GetFeaturedBooks() => bookRepository.GetFeaturedBooks();

        public List<BookDto> GetNewArrivals(int limit) => bookRepository.GetNewArrivals(limit);

        public List<BookDto> SearchBooks(string query, int? categoryId) =>
            bookRepository.SearchBooks(query, categoryId);

        public int CreateBook(string title, string isbn, string description, string coverImage,
            int publicationYear, int totalCopies, int isFeatured, int categoryId, int publisherId) =>
            bookRepository.CreateBook(title, isbn, description, coverImage, publicationYear,
                totalCopies, isFeatured, categoryId, publisherId);

        public void UpdateBook(int id, string title, string isbn, string description, string coverImage,
            int publicationYear, int totalCopies, int availableCopies, int isFeatured,
            int categoryId, int publisherId) =>
            bookRepository.UpdateBook(id, title, isbn, description, coverImage, publicationYear,
                totalCopies, availableCopies, isFeatured, categoryId, publisherId);

        public void DeleteBook(int id) => bookRepository.DeleteBook(id);

        public void AddAuthorToBook(int bookId, int authorId) =>
            bookRepository.AddAuthorToBook(bookId, authorId);

        public void ClearBookAuthors(int bookId) => bookRepository.ClearBookAuthors(bookId);

        public List<BookAuthorDto> GetBookAuthors(int bookId) => bookRepository.GetBookAuthors(bookId);
    }
}

