using LibraryProject.Core.Models;

namespace LibraryProject.Core.Interfaces.Repositories
{
    public interface IAuthorRepository
    {
        List<Author> GetAllAuthors();
        Author? GetAuthorById(int id);
        void CreateAuthor(string name, string biography);
        void UpdateAuthor(int id, string name, string biography);
        void DeleteAuthor(int id);
    }
}

