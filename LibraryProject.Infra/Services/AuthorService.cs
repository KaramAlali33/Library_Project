using LibraryProject.Core.Interfaces.Repositories;
using LibraryProject.Core.Interfaces.Services;
using LibraryProject.Core.Models;

namespace LibraryProject.Core.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly IAuthorRepository authorRepository;

        public AuthorService(IAuthorRepository _authorRepository)
        {
            authorRepository = _authorRepository;
        }

        public List<Author> GetAllAuthors() => authorRepository.GetAllAuthors();

        public Author? GetAuthorById(int id) => authorRepository.GetAuthorById(id);

        public void CreateAuthor(string name, string biography) =>
            authorRepository.CreateAuthor(name, biography);

        public void UpdateAuthor(int id, string name, string biography) =>
            authorRepository.UpdateAuthor(id, name, biography);

        public void DeleteAuthor(int id) => authorRepository.DeleteAuthor(id);
    }
}

