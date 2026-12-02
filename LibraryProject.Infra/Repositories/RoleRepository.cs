using Dapper;
using LibraryProject.Core.Common;
using LibraryProject.Core.Interfaces.Repositories;
using LibraryProject.Core.Models;
using LibraryProject.Infra.Common;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace LibraryProject.Infra.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly IDbContext dbContext;

        public RoleRepository(IDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public List<Role> GetAllRoles()
        {
            var parameter = new OracleDynamicParameters();
            parameter.AddRefCursor("p_cursor");
            IEnumerable<Role> result = dbContext.Connection.Query<Role>(
                "Role_Package.GetAllRoles", parameter, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public Role? GetRoleById(int id)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_id", id, OracleDbType.Int32, ParameterDirection.Input);
            parameter.AddRefCursor("p_cursor");
            IEnumerable<Role> result = dbContext.Connection.Query<Role>(
                "Role_Package.GetRoleById", parameter, commandType: CommandType.StoredProcedure);
            return result.FirstOrDefault();
        }

        public void CreateRole(string roleName)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_role_name", roleName, OracleDbType.Varchar2, ParameterDirection.Input);
            dbContext.Connection.Execute("Role_Package.CreateRole", parameter, commandType: CommandType.StoredProcedure);
        }

        public void UpdateRole(int id, string roleName)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_id", id, OracleDbType.Int32, ParameterDirection.Input);
            parameter.Add("p_role_name", roleName, OracleDbType.Varchar2, ParameterDirection.Input);
            dbContext.Connection.Execute("Role_Package.UpdateRole", parameter, commandType: CommandType.StoredProcedure);
        }

        public void DeleteRole(int id)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_id", id, OracleDbType.Int32, ParameterDirection.Input);
            dbContext.Connection.Execute("Role_Package.DeleteRole", parameter, commandType: CommandType.StoredProcedure);
        }
    }
}
