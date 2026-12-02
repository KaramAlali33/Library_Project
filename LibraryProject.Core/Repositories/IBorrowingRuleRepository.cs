using LibraryProject.Core.Models;

namespace LibraryProject.Core.Interfaces.Repositories
{
    public interface IBorrowingRuleRepository
    {
        List<BorrowingRule> GetAllRules();
        BorrowingRule? GetActiveRule();
        BorrowingRule? GetRuleById(int id);
        void CreateRule(string ruleName, decimal maxDays, decimal maxBooks, decimal fine, int isActive);
        void UpdateRule(int id, string ruleName, decimal maxDays, decimal maxBooks, decimal fine, int isActive);
        void DeleteRule(int id);
    }
}

