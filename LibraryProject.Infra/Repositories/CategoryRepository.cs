using Dapper;
using LibraryProject.Core.Common;
using LibraryProject.Core.Interfaces.Repositories;
using LibraryProject.Core.Models;
using LibraryProject.Infra.Common;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace LibraryProject.Infra.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly IDbContext dbContext;

        public CategoryRepository(IDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public List<Category> GetAllCategories()
        {
            var parameter = new OracleDynamicParameters();
            parameter.AddRefCursor("p_cursor");
            IEnumerable<Category> result = dbContext.Connection.Query<Category>(
                "Category_Package.GetAllCategories", parameter, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public Category? GetCategoryById(int id)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_id", id, OracleDbType.Int32, ParameterDirection.Input);
            parameter.AddRefCursor("p_cursor");
            IEnumerable<Category> result = dbContext.Connection.Query<Category>(
                "Category_Package.GetCategoryById", parameter, commandType: CommandType.StoredProcedure);
            return result.FirstOrDefault();
        }

        public void CreateCategory(string name, string description)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_name", name, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.Add("p_description", description, OracleDbType.Varchar2, ParameterDirection.Input);
            dbContext.Connection.Execute("Category_Package.CreateCategory", parameter, commandType: CommandType.StoredProcedure);
        }

        public void UpdateCategory(int id, string name, string description)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_id", id, OracleDbType.Int32, ParameterDirection.Input);
            parameter.Add("p_name", name, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.Add("p_description", description, OracleDbType.Varchar2, ParameterDirection.Input);
            dbContext.Connection.Execute("Category_Package.UpdateCategory", parameter, commandType: CommandType.StoredProcedure);
        }

        public void DeleteCategory(int id)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_id", id, OracleDbType.Int32, ParameterDirection.Input);
            dbContext.Connection.Execute("Category_Package.DeleteCategory", parameter, commandType: CommandType.StoredProcedure);
        }
    }
}
