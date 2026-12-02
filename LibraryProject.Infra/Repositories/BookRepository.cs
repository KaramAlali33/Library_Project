using Dapper;
using LibraryProject.Core.Common;
using LibraryProject.Core.DTOs;
using LibraryProject.Core.Interfaces.Repositories;
using LibraryProject.Infra.Common;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace LibraryProject.Infra.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly IDbContext dbContext;

        public BookRepository(IDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public List<BookDto> GetAllBooks()
        {
            var parameter = new OracleDynamicParameters();
            parameter.AddRefCursor("p_cursor");
            IEnumerable<BookDto> result = dbContext.Connection.Query<BookDto>(
                "Book_Package.GetAllBooks", parameter, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public BookDto? GetBookById(int id)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_id", id, OracleDbType.Int32, ParameterDirection.Input);
            parameter.AddRefCursor("p_cursor");
            IEnumerable<BookDto> result = dbContext.Connection.Query<BookDto>(
                "Book_Package.GetBookById", parameter, commandType: CommandType.StoredProcedure);
            return result.FirstOrDefault();
        }

        public List<BookDto> GetFeaturedBooks()
        {
            var parameter = new OracleDynamicParameters();
            parameter.AddRefCursor("p_cursor");
            IEnumerable<BookDto> result = dbContext.Connection.Query<BookDto>(
                "Book_Package.GetFeaturedBooks", parameter, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public List<BookDto> GetNewArrivals(int limit)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_limit", limit, OracleDbType.Int32, ParameterDirection.Input);
            parameter.AddRefCursor("p_cursor");
            IEnumerable<BookDto> result = dbContext.Connection.Query<BookDto>(
                "Book_Package.GetNewArrivals", parameter, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public List<BookDto> SearchBooks(string query, int? categoryId)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_query", query, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.Add("p_category_id", categoryId, OracleDbType.Int32, ParameterDirection.Input);
            parameter.AddRefCursor("p_cursor");
            IEnumerable<BookDto> result = dbContext.Connection.Query<BookDto>(
                "Book_Package.SearchBooks", parameter, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public int CreateBook(string title, string isbn, string description, string coverImage,
            int publicationYear, int totalCopies, int isFeatured, int categoryId, int publisherId)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_title", title, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.Add("p_isbn", isbn, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.Add("p_description", description, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.Add("p_cover_image", coverImage, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.Add("p_publication_year", publicationYear, OracleDbType.Int32, ParameterDirection.Input);
            parameter.Add("p_total_copies", totalCopies, OracleDbType.Int32, ParameterDirection.Input);
            parameter.Add("p_is_featured", isFeatured, OracleDbType.Int32, ParameterDirection.Input);
            parameter.Add("p_category_id", categoryId, OracleDbType.Int32, ParameterDirection.Input);
            parameter.Add("p_publisher_id", publisherId, OracleDbType.Int32, ParameterDirection.Input);
            parameter.Add("p_book_id", null, OracleDbType.Int32, ParameterDirection.Output);
            dbContext.Connection.Execute("Book_Package.CreateBook", parameter, commandType: CommandType.StoredProcedure);
            return parameter.Get<int>("p_book_id");
        }

        public void UpdateBook(int id, string title, string isbn, string description, string coverImage,
            int publicationYear, int totalCopies, int availableCopies, int isFeatured,
            int categoryId, int publisherId)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_id", id, OracleDbType.Int32, ParameterDirection.Input);
            parameter.Add("p_title", title, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.Add("p_isbn", isbn, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.Add("p_description", description, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.Add("p_cover_image", coverImage, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.Add("p_publication_year", publicationYear, OracleDbType.Int32, ParameterDirection.Input);
            parameter.Add("p_total_copies", totalCopies, OracleDbType.Int32, ParameterDirection.Input);
            parameter.Add("p_available_copies", availableCopies, OracleDbType.Int32, ParameterDirection.Input);
            parameter.Add("p_is_featured", isFeatured, OracleDbType.Int32, ParameterDirection.Input);
            parameter.Add("p_category_id", categoryId, OracleDbType.Int32, ParameterDirection.Input);
            parameter.Add("p_publisher_id", publisherId, OracleDbType.Int32, ParameterDirection.Input);
            dbContext.Connection.Execute("Book_Package.UpdateBook", parameter, commandType: CommandType.StoredProcedure);
        }

        public void DeleteBook(int id)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_id", id, OracleDbType.Int32, ParameterDirection.Input);
            dbContext.Connection.Execute("Book_Package.DeleteBook", parameter, commandType: CommandType.StoredProcedure);
        }

        public void AddAuthorToBook(int bookId, int authorId)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_book_id", bookId, OracleDbType.Int32, ParameterDirection.Input);
            parameter.Add("p_author_id", authorId, OracleDbType.Int32, ParameterDirection.Input);
            dbContext.Connection.Execute("Book_Package.AddAuthorToBook", parameter, commandType: CommandType.StoredProcedure);
        }

        public void ClearBookAuthors(int bookId)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_book_id", bookId, OracleDbType.Int32, ParameterDirection.Input);
            dbContext.Connection.Execute("Book_Package.ClearBookAuthors", parameter, commandType: CommandType.StoredProcedure);
        }

        public List<BookAuthorDto> GetBookAuthors(int bookId)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_book_id", bookId, OracleDbType.Int32, ParameterDirection.Input);
            parameter.AddRefCursor("p_cursor");
            IEnumerable<BookAuthorDto> result = dbContext.Connection.Query<BookAuthorDto>(
                "Book_Package.GetBookAuthors", parameter, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }
    }
}
