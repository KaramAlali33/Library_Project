using Dapper;
using LibraryProject.Core.Common;
using LibraryProject.Core.DTOs;
using LibraryProject.Core.Interfaces.Repositories;
using LibraryProject.Infra.Common;
using System.Data;

namespace LibraryProject.Infra.Repositories
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly IDbContext dbContext;

        public DashboardRepository(IDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public DashboardStatsDto GetDashboardStats()
        {
            var parameter = new OracleDynamicParameters();
            parameter.AddRefCursor("p_cursor");
            IEnumerable<DashboardStatsDto> result = dbContext.Connection.Query<DashboardStatsDto>(
                "Dashboard_Package.GetDashboardStats", parameter, commandType: CommandType.StoredProcedure);
            return result.First();
        }

        public List<BorrowingChartDto> GetBorrowingChartByCategory()
        {
            var parameter = new OracleDynamicParameters();
            parameter.AddRefCursor("p_cursor");
            IEnumerable<BorrowingChartDto> result = dbContext.Connection.Query<BorrowingChartDto>(
                "Dashboard_Package.GetBorrowingChartByCategory", parameter, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public List<PopularBookDto> GetPopularBooks(int limit)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_limit", limit, Oracle.ManagedDataAccess.Client.OracleDbType.Int32, ParameterDirection.Input);
            parameter.AddRefCursor("p_cursor");
            IEnumerable<PopularBookDto> result = dbContext.Connection.Query<PopularBookDto>(
                "Dashboard_Package.GetPopularBooks", parameter, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }
    }
}
