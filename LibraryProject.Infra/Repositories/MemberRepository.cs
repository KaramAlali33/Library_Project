using Dapper;
using LibraryProject.Core.Common;
using LibraryProject.Core.Interfaces.Repositories;
using LibraryProject.Core.Models;
using LibraryProject.Infra.Common;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace LibraryProject.Infra.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly IDbContext dbContext;

        public MemberRepository(IDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public List<Member> GetAllMembers()
        {
            var parameter = new OracleDynamicParameters();
            parameter.AddRefCursor("p_cursor");
            IEnumerable<Member> result = dbContext.Connection.Query<Member>(
                "Member_Package.GetAllMembers", parameter, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public Member? GetMemberById(int id)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_id", id, OracleDbType.Int32, ParameterDirection.Input);
            parameter.AddRefCursor("p_cursor");
            IEnumerable<Member> result = dbContext.Connection.Query<Member>(
                "Member_Package.GetMemberById", parameter, commandType: CommandType.StoredProcedure);
            return result.FirstOrDefault();
        }

        public Member? GetMemberByEmail(string email)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_email", email, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.AddRefCursor("p_cursor");
            IEnumerable<Member> result = dbContext.Connection.Query<Member>(
                "Member_Package.GetMemberByEmail", parameter, commandType: CommandType.StoredProcedure);
            return result.FirstOrDefault();
        }

        public int CreateMember(string fullName, string email, string phone, string address)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_full_name", fullName, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.Add("p_email", email, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.Add("p_phone", phone, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.Add("p_address", address, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.Add("p_member_id", null, OracleDbType.Int32, ParameterDirection.Output);
            dbContext.Connection.Execute("Member_Package.CreateMember", parameter, commandType: CommandType.StoredProcedure);
            return parameter.Get<int>("p_member_id");
        }

        public void UpdateMember(int id, string fullName, string email, string phone, string address, string status)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_id", id, OracleDbType.Int32, ParameterDirection.Input);
            parameter.Add("p_full_name", fullName, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.Add("p_email", email, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.Add("p_phone", phone, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.Add("p_address", address, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.Add("p_status", status, OracleDbType.Varchar2, ParameterDirection.Input);
            dbContext.Connection.Execute("Member_Package.UpdateMember", parameter, commandType: CommandType.StoredProcedure);
        }

        public void DeleteMember(int id)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_id", id, OracleDbType.Int32, ParameterDirection.Input);
            dbContext.Connection.Execute("Member_Package.DeleteMember", parameter, commandType: CommandType.StoredProcedure);
        }
    }
}
