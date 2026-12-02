using Dapper;
using LibraryProject.Core.Common;
using LibraryProject.Core.Interfaces.Repositories;
using LibraryProject.Core.Models;
using LibraryProject.Infra.Common;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace LibraryProject.Infra.Repositories
{
    public class AuthorRepository : IAuthorRepository
    {
        private readonly IDbContext dbContext;

        public AuthorRepository(IDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public List<Author> GetAllAuthors()
        {
            var parameter = new OracleDynamicParameters();
            parameter.AddRefCursor("p_cursor");
            IEnumerable<Author> result = dbContext.Connection.Query<Author>(
                "Author_Package.GetAllAuthors", parameter, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public Author? GetAuthorById(int id)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_id", id, OracleDbType.Int32, ParameterDirection.Input);
            parameter.AddRefCursor("p_cursor");
            IEnumerable<Author> result = dbContext.Connection.Query<Author>(
                "Author_Package.GetAuthorById", parameter, commandType: CommandType.StoredProcedure);
            return result.FirstOrDefault();
        }

        public void CreateAuthor(string name, string biography)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_name", name, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.Add("p_biography", biography, OracleDbType.Varchar2, ParameterDirection.Input);
            dbContext.Connection.Execute("Author_Package.CreateAuthor", parameter, commandType: CommandType.StoredProcedure);
        }

        public void UpdateAuthor(int id, string name, string biography)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_id", id, OracleDbType.Int32, ParameterDirection.Input);
            parameter.Add("p_name", name, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.Add("p_biography", biography, OracleDbType.Varchar2, ParameterDirection.Input);
            dbContext.Connection.Execute("Author_Package.UpdateAuthor", parameter, commandType: CommandType.StoredProcedure);
        }

        public void DeleteAuthor(int id)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_id", id, OracleDbType.Int32, ParameterDirection.Input);
            dbContext.Connection.Execute("Author_Package.DeleteAuthor", parameter, commandType: CommandType.StoredProcedure);
        }
    }
}
