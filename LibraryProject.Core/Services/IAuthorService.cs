using LibraryProject.Core.Models;

namespace LibraryProject.Core.Interfaces.Services
{
    public interface IAuthorService
    {
        List<Author> GetAllAuthors();
        Author? GetAuthorById(int id);
        void CreateAuthor(string name, string biography);
        void UpdateAuthor(int id, string name, string biography);
        void DeleteAuthor(int id);
    }
}

