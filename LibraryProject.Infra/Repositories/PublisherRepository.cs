using Dapper;
using LibraryProject.Core.Common;
using LibraryProject.Core.Interfaces.Repositories;
using LibraryProject.Core.Models;
using LibraryProject.Infra.Common;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace LibraryProject.Infra.Repositories
{
    public class PublisherRepository : IPublisherRepository
    {
        private readonly IDbContext dbContext;

        public PublisherRepository(IDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public List<Publisher> GetAllPublishers()
        {
            var parameter = new OracleDynamicParameters();
            parameter.AddRefCursor("p_cursor");
            IEnumerable<Publisher> result = dbContext.Connection.Query<Publisher>(
                "Publisher_Package.GetAllPublishers", parameter, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public Publisher? GetPublisherById(int id)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_id", id, OracleDbType.Int32, ParameterDirection.Input);
            parameter.AddRefCursor("p_cursor");
            IEnumerable<Publisher> result = dbContext.Connection.Query<Publisher>(
                "Publisher_Package.GetPublisherById", parameter, commandType: CommandType.StoredProcedure);
            return result.FirstOrDefault();
        }

        public void CreatePublisher(string name, string address, string phone)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_name", name, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.Add("p_address", address, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.Add("p_phone", phone, OracleDbType.Varchar2, ParameterDirection.Input);
            dbContext.Connection.Execute("Publisher_Package.CreatePublisher", parameter, commandType: CommandType.StoredProcedure);
        }

        public void UpdatePublisher(int id, string name, string address, string phone)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_id", id, OracleDbType.Int32, ParameterDirection.Input);
            parameter.Add("p_name", name, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.Add("p_address", address, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.Add("p_phone", phone, OracleDbType.Varchar2, ParameterDirection.Input);
            dbContext.Connection.Execute("Publisher_Package.UpdatePublisher", parameter, commandType: CommandType.StoredProcedure);
        }

        public void DeletePublisher(int id)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_id", id, OracleDbType.Int32, ParameterDirection.Input);
            dbContext.Connection.Execute("Publisher_Package.DeletePublisher", parameter, commandType: CommandType.StoredProcedure);
        }
    }
}
