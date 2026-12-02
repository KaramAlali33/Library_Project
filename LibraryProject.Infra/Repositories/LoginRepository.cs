using Dapper;
using LibraryProject.Core.Common;
using LibraryProject.Core.DTOs;
using LibraryProject.Core.Interfaces.Repositories;
using LibraryProject.Infra.Common;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace LibraryProject.Infra.Repositories
{
    public class LoginRepository : ILoginRepository
    {
        private readonly IDbContext dbContext;

        public LoginRepository(IDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public List<LoginDto> GetAllLogins()
        {
            var parameter = new OracleDynamicParameters();
            parameter.AddRefCursor("p_cursor");
            IEnumerable<LoginDto> result = dbContext.Connection.Query<LoginDto>(
                "Login_Package.GetAllLogins", parameter, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public LoginDto? GetLoginById(int id)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_id", id, OracleDbType.Int32, ParameterDirection.Input);
            parameter.AddRefCursor("p_cursor");
            IEnumerable<LoginDto> result = dbContext.Connection.Query<LoginDto>(
                "Login_Package.GetLoginById", parameter, commandType: CommandType.StoredProcedure);
            return result.FirstOrDefault();
        }

        public LoginDto? GetLoginByUsername(string username)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_username", username, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.AddRefCursor("p_cursor");
            IEnumerable<LoginDto> result = dbContext.Connection.Query<LoginDto>(
                "Login_Package.GetLoginByUsername", parameter, commandType: CommandType.StoredProcedure);
            return result.FirstOrDefault();
        }

        public void CreateLogin(string username, string passwordHash, int roleId, int? memberId)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_username", username, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.Add("p_password_hash", passwordHash, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.Add("p_role_id", roleId, OracleDbType.Int32, ParameterDirection.Input);
            parameter.Add("p_member_id", memberId, OracleDbType.Int32, ParameterDirection.Input);
            dbContext.Connection.Execute("Login_Package.CreateLogin", parameter, commandType: CommandType.StoredProcedure);
        }

        public void UpdateLogin(int id, string username, string passwordHash, int roleId, int? memberId)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_id", id, OracleDbType.Int32, ParameterDirection.Input);
            parameter.Add("p_username", username, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.Add("p_password_hash", passwordHash, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.Add("p_role_id", roleId, OracleDbType.Int32, ParameterDirection.Input);
            parameter.Add("p_member_id", memberId, OracleDbType.Int32, ParameterDirection.Input);
            dbContext.Connection.Execute("Login_Package.UpdateLogin", parameter, commandType: CommandType.StoredProcedure);
        }

        public void DeleteLogin(int id)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_id", id, OracleDbType.Int32, ParameterDirection.Input);
            dbContext.Connection.Execute("Login_Package.DeleteLogin", parameter, commandType: CommandType.StoredProcedure);
        }

        public LoginDto? AuthenticateUser(string username)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_username", username, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.AddRefCursor("p_cursor");
            IEnumerable<LoginDto> result = dbContext.Connection.Query<LoginDto>(
                "Login_Package.AuthenticateUser", parameter, commandType: CommandType.StoredProcedure);
            return result.FirstOrDefault();
        }
    }
}
