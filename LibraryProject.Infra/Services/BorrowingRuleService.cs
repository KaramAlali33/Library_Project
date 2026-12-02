using LibraryProject.Core.Interfaces.Repositories;
using LibraryProject.Core.Interfaces.Services;
using LibraryProject.Core.Models;

namespace LibraryProject.Core.Services
{
    public class BorrowingRuleService : IBorrowingRuleService
    {
        private readonly IBorrowingRuleRepository borrowingRuleRepository;

        public BorrowingRuleService(IBorrowingRuleRepository _borrowingRuleRepository)
        {
            borrowingRuleRepository = _borrowingRuleRepository;
        }

        public List<BorrowingRule> GetAllRules() => borrowingRuleRepository.GetAllRules();

        public BorrowingRule? GetActiveRule() => borrowingRuleRepository.GetActiveRule();

        public BorrowingRule? GetRuleById(int id) => borrowingRuleRepository.GetRuleById(id);

        public void CreateRule(string ruleName, decimal maxDays, decimal maxBooks, decimal fine, int isActive) =>
            borrowingRuleRepository.CreateRule(ruleName, maxDays, maxBooks, fine, isActive);

        public void UpdateRule(int id, string ruleName, decimal maxDays, decimal maxBooks, decimal fine, int isActive) =>
            borrowingRuleRepository.UpdateRule(id, ruleName, maxDays, maxBooks, fine, isActive);

        public void DeleteRule(int id) => borrowingRuleRepository.DeleteRule(id);
    }
}

