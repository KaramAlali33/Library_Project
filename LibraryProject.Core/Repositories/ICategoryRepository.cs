using LibraryProject.Core.Models;

namespace LibraryProject.Core.Interfaces.Repositories
{
    public interface ICategoryRepository
    {
        List<Category> GetAllCategories();
        Category? GetCategoryById(int id);
        void CreateCategory(string name, string description);
        void UpdateCategory(int id, string name, string description);
        void DeleteCategory(int id);
    }
}

