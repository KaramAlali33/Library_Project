using LibraryProject.Core.DTOs;
using LibraryProject.Core.Models;

namespace LibraryProject.Core.Interfaces.Repositories
{
    public interface ILoginRepository
    {
        List<LoginDto> GetAllLogins();
        LoginDto? GetLoginById(int id);
        LoginDto? GetLoginByUsername(string username);
        void CreateLogin(string username, string passwordHash, int roleId, int? memberId);
        void UpdateLogin(int id, string username, string passwordHash, int roleId, int? memberId);
        void DeleteLogin(int id);
        LoginDto? AuthenticateUser(string username);
    }
}

