using LibraryProject.Core.DTOs;

namespace LibraryProject.Core.Interfaces.Repositories
{
    public interface IBorrowingRepository
    {
        List<BorrowingDto> GetAllBorrowings();
        BorrowingDto? GetBorrowingById(int id);
        List<BorrowingDto> GetBorrowingsByMemberId(int memberId);
        List<BorrowingDto> GetActiveBorrowings();
        List<BorrowingDto> GetOverdueBorrowings();
        int RequestBorrowing(int memberId, int bookId, string? notes);
        void ApproveBorrowing(int borrowingId, int adminId);
        void BorrowBook(int borrowingId, int adminId);
        void ReturnBook(int borrowingId, string? notes);
        void RejectBorrowing(int borrowingId, int adminId, string? notes);
        void CancelBorrowing(int borrowingId, int memberId);
        void PayFine(int borrowingId);
    }
}

