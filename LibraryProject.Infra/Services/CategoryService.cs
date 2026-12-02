using LibraryProject.Core.Interfaces.Repositories;
using LibraryProject.Core.Interfaces.Services;
using LibraryProject.Core.Models;

namespace LibraryProject.Core.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository categoryRepository;

        public CategoryService(ICategoryRepository _categoryRepository)
        {
            categoryRepository = _categoryRepository;
        }

        public List<Category> GetAllCategories() => categoryRepository.GetAllCategories();

        public Category? GetCategoryById(int id) => categoryRepository.GetCategoryById(id);

        public void CreateCategory(string name, string description) =>
            categoryRepository.CreateCategory(name, description);

        public void UpdateCategory(int id, string name, string description) =>
            categoryRepository.UpdateCategory(id, name, description);

        public void DeleteCategory(int id) => categoryRepository.DeleteCategory(id);
    }
}

