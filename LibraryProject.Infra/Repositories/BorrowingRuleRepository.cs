using Dapper;
using LibraryProject.Core.Common;
using LibraryProject.Core.Interfaces.Repositories;
using LibraryProject.Core.Models;
using LibraryProject.Infra.Common;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace LibraryProject.Infra.Repositories
{
    public class BorrowingRuleRepository : IBorrowingRuleRepository
    {
        private readonly IDbContext dbContext;

        public BorrowingRuleRepository(IDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public List<BorrowingRule> GetAllRules()
        {
            var parameter = new OracleDynamicParameters();
            parameter.AddRefCursor("p_cursor");
            IEnumerable<BorrowingRule> result = dbContext.Connection.Query<BorrowingRule>(
                "BorrowingRule_Package.GetAllRules", parameter, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public BorrowingRule? GetActiveRule()
        {
            var parameter = new OracleDynamicParameters();
            parameter.AddRefCursor("p_cursor");
            IEnumerable<BorrowingRule> result = dbContext.Connection.Query<BorrowingRule>(
                "BorrowingRule_Package.GetActiveRule", parameter, commandType: CommandType.StoredProcedure);
            return result.FirstOrDefault();
        }

        public BorrowingRule? GetRuleById(int id)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_id", id, OracleDbType.Int32, ParameterDirection.Input);
            parameter.AddRefCursor("p_cursor");
            IEnumerable<BorrowingRule> result = dbContext.Connection.Query<BorrowingRule>(
                "BorrowingRule_Package.GetRuleById", parameter, commandType: CommandType.StoredProcedure);
            return result.FirstOrDefault();
        }

        public void CreateRule(string ruleName, decimal maxDays, decimal maxBooks, decimal fine, int isActive)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_rule_name", ruleName, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.Add("p_max_days", maxDays, OracleDbType.Decimal, ParameterDirection.Input);
            parameter.Add("p_max_books", maxBooks, OracleDbType.Decimal, ParameterDirection.Input);
            parameter.Add("p_fine", fine, OracleDbType.Decimal, ParameterDirection.Input);
            parameter.Add("p_is_active", isActive, OracleDbType.Int32, ParameterDirection.Input);
            dbContext.Connection.Execute("BorrowingRule_Package.CreateRule", parameter, commandType: CommandType.StoredProcedure);
        }

        public void UpdateRule(int id, string ruleName, decimal maxDays, decimal maxBooks, decimal fine, int isActive)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_id", id, OracleDbType.Int32, ParameterDirection.Input);
            parameter.Add("p_rule_name", ruleName, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.Add("p_max_days", maxDays, OracleDbType.Decimal, ParameterDirection.Input);
            parameter.Add("p_max_books", maxBooks, OracleDbType.Decimal, ParameterDirection.Input);
            parameter.Add("p_fine", fine, OracleDbType.Decimal, ParameterDirection.Input);
            parameter.Add("p_is_active", isActive, OracleDbType.Int32, ParameterDirection.Input);
            dbContext.Connection.Execute("BorrowingRule_Package.UpdateRule", parameter, commandType: CommandType.StoredProcedure);
        }

        public void DeleteRule(int id)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_id", id, OracleDbType.Int32, ParameterDirection.Input);
            dbContext.Connection.Execute("BorrowingRule_Package.DeleteRule", parameter, commandType: CommandType.StoredProcedure);
        }
    }
}
