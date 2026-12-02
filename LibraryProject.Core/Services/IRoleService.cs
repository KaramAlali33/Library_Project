using LibraryProject.Core.Models;

namespace LibraryProject.Core.Interfaces.Services
{
    public interface IRoleService
    {
        List<Role> GetAllRoles();
        Role? GetRoleById(int id);
        void CreateRole(string roleName);
        void UpdateRole(int id, string roleName);
        void DeleteRole(int id);
    }
}

