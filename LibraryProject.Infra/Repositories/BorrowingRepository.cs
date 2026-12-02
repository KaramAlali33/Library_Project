using Dapper;
using LibraryProject.Core.Common;
using LibraryProject.Core.DTOs;
using LibraryProject.Core.Interfaces.Repositories;
using LibraryProject.Infra.Common;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace LibraryProject.Infra.Repositories
{
    public class BorrowingRepository : IBorrowingRepository
    {
        private readonly IDbContext dbContext;

        public BorrowingRepository(IDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public List<BorrowingDto> GetAllBorrowings()
        {
            var parameter = new OracleDynamicParameters();
            parameter.AddRefCursor("p_cursor");
            IEnumerable<BorrowingDto> result = dbContext.Connection.Query<BorrowingDto>(
                "Borrowing_Package.GetAllBorrowings", parameter, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public BorrowingDto? GetBorrowingById(int id)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_id", id, OracleDbType.Int32, ParameterDirection.Input);
            parameter.AddRefCursor("p_cursor");
            IEnumerable<BorrowingDto> result = dbContext.Connection.Query<BorrowingDto>(
                "Borrowing_Package.GetBorrowingById", parameter, commandType: CommandType.StoredProcedure);
            return result.FirstOrDefault();
        }

        public List<BorrowingDto> GetBorrowingsByMemberId(int memberId)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_member_id", memberId, OracleDbType.Int32, ParameterDirection.Input);
            parameter.AddRefCursor("p_cursor");
            IEnumerable<BorrowingDto> result = dbContext.Connection.Query<BorrowingDto>(
                "Borrowing_Package.GetBorrowingsByMemberId", parameter, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public List<BorrowingDto> GetActiveBorrowings()
        {
            var parameter = new OracleDynamicParameters();
            parameter.AddRefCursor("p_cursor");
            IEnumerable<BorrowingDto> result = dbContext.Connection.Query<BorrowingDto>(
                "Borrowing_Package.GetActiveBorrowings", parameter, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public List<BorrowingDto> GetOverdueBorrowings()
        {
            var parameter = new OracleDynamicParameters();
            parameter.AddRefCursor("p_cursor");
            IEnumerable<BorrowingDto> result = dbContext.Connection.Query<BorrowingDto>(
                "Borrowing_Package.GetOverdueBorrowings", parameter, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public int RequestBorrowing(int memberId, int bookId, string? notes)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_member_id", memberId, OracleDbType.Int32, ParameterDirection.Input);
            parameter.Add("p_book_id", bookId, OracleDbType.Int32, ParameterDirection.Input);
            parameter.Add("p_notes", notes, OracleDbType.Varchar2, ParameterDirection.Input);
            parameter.Add("p_borrowing_id", null, OracleDbType.Int32, ParameterDirection.Output);
            dbContext.Connection.Execute("Borrowing_Package.RequestBorrowing", parameter, commandType: CommandType.StoredProcedure);
            return parameter.Get<int>("p_borrowing_id");
        }

        public void ApproveBorrowing(int borrowingId, int adminId)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_borrowing_id", borrowingId, OracleDbType.Int32, ParameterDirection.Input);
            parameter.Add("p_admin_id", adminId, OracleDbType.Int32, ParameterDirection.Input);
            dbContext.Connection.Execute("Borrowing_Package.ApproveBorrowing", parameter, commandType: CommandType.StoredProcedure);
        }

        public void BorrowBook(int borrowingId, int adminId)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_borrowing_id", borrowingId, OracleDbType.Int32, ParameterDirection.Input);
            parameter.Add("p_admin_id", adminId, OracleDbType.Int32, ParameterDirection.Input);
            dbContext.Connection.Execute("Borrowing_Package.BorrowBook", parameter, commandType: CommandType.StoredProcedure);
        }

        public void ReturnBook(int borrowingId, string? notes)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_borrowing_id", borrowingId, OracleDbType.Int32, ParameterDirection.Input);
            parameter.Add("p_notes", notes, OracleDbType.Varchar2, ParameterDirection.Input);
            dbContext.Connection.Execute("Borrowing_Package.ReturnBook", parameter, commandType: CommandType.StoredProcedure);
        }

        public void RejectBorrowing(int borrowingId, int adminId, string? notes)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_borrowing_id", borrowingId, OracleDbType.Int32, ParameterDirection.Input);
            parameter.Add("p_admin_id", adminId, OracleDbType.Int32, ParameterDirection.Input);
            parameter.Add("p_notes", notes, OracleDbType.Varchar2, ParameterDirection.Input);
            dbContext.Connection.Execute("Borrowing_Package.RejectBorrowing", parameter, commandType: CommandType.StoredProcedure);
        }

        public void CancelBorrowing(int borrowingId, int memberId)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_borrowing_id", borrowingId, OracleDbType.Int32, ParameterDirection.Input);
            parameter.Add("p_member_id", memberId, OracleDbType.Int32, ParameterDirection.Input);
            dbContext.Connection.Execute("Borrowing_Package.CancelBorrowing", parameter, commandType: CommandType.StoredProcedure);
        }

        public void PayFine(int borrowingId)
        {
            var parameter = new OracleDynamicParameters();
            parameter.Add("p_borrowing_id", borrowingId, OracleDbType.Int32, ParameterDirection.Input);
            dbContext.Connection.Execute("Borrowing_Package.PayFine", parameter, commandType: CommandType.StoredProcedure);
        }
    }
}
