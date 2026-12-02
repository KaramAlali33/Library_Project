using LibraryProject.Core.DTOs;
using LibraryProject.Core.Interfaces.Repositories;
using LibraryProject.Core.Interfaces.Services;

namespace LibraryProject.Core.Services
{
    public class LoginService : ILoginService
    {
        private readonly ILoginRepository loginRepository;

        public LoginService(ILoginRepository _loginRepository)
        {
            loginRepository = _loginRepository;
        }

        public List<LoginDto> GetAllLogins() => loginRepository.GetAllLogins();

        public LoginDto? GetLoginById(int id) => loginRepository.GetLoginById(id);

        public LoginDto? GetLoginByUsername(string username) => loginRepository.GetLoginByUsername(username);

        public void CreateLogin(string username, string passwordHash, int roleId, int? memberId) =>
            loginRepository.CreateLogin(username, passwordHash, roleId, memberId);

        public void UpdateLogin(int id, string username, string passwordHash, int roleId, int? memberId) =>
            loginRepository.UpdateLogin(id, username, passwordHash, roleId, memberId);

        public void DeleteLogin(int id) => loginRepository.DeleteLogin(id);

        public LoginDto? AuthenticateUser(string username) => loginRepository.AuthenticateUser(username);
    }
}

