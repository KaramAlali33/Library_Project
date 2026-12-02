using LibraryProject.Core.DTOs;
using LibraryProject.Core.Interfaces.Repositories;
using LibraryProject.Core.Interfaces.Services;

namespace LibraryProject.Core.Services
{
    public class BorrowingService : IBorrowingService
    {
        private readonly IBorrowingRepository borrowingRepository;

        public BorrowingService(IBorrowingRepository _borrowingRepository)
        {
            borrowingRepository = _borrowingRepository;
        }

        public List<BorrowingDto> GetAllBorrowings() => borrowingRepository.GetAllBorrowings();

        public BorrowingDto? GetBorrowingById(int id) => borrowingRepository.GetBorrowingById(id);

        public List<BorrowingDto> GetBorrowingsByMemberId(int memberId) =>
            borrowingRepository.GetBorrowingsByMemberId(memberId);

        public List<BorrowingDto> GetActiveBorrowings() => borrowingRepository.GetActiveBorrowings();

        public List<BorrowingDto> GetOverdueBorrowings() => borrowingRepository.GetOverdueBorrowings();

        public int RequestBorrowing(int memberId, int bookId, string? notes) =>
            borrowingRepository.RequestBorrowing(memberId, bookId, notes);

        public void ApproveBorrowing(int borrowingId, int adminId) =>
            borrowingRepository.ApproveBorrowing(borrowingId, adminId);

        public void BorrowBook(int borrowingId, int adminId) =>
            borrowingRepository.BorrowBook(borrowingId, adminId);

        public void ReturnBook(int borrowingId, string? notes) =>
            borrowingRepository.ReturnBook(borrowingId, notes);

        public void RejectBorrowing(int borrowingId, int adminId, string? notes) =>
            borrowingRepository.RejectBorrowing(borrowingId, adminId, notes);

        public void CancelBorrowing(int borrowingId, int memberId) =>
            borrowingRepository.CancelBorrowing(borrowingId, memberId);

        public void PayFine(int borrowingId) => borrowingRepository.PayFine(borrowingId);
    }
}

