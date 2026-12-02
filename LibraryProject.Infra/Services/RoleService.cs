using LibraryProject.Core.Interfaces.Repositories;
using LibraryProject.Core.Interfaces.Services;
using LibraryProject.Core.Models;

namespace LibraryProject.Core.Services
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository roleRepository;

        public RoleService(IRoleRepository _roleRepository)
        {
            roleRepository = _roleRepository;
        }

        public List<Role> GetAllRoles() => roleRepository.GetAllRoles();

        public Role? GetRoleById(int id) => roleRepository.GetRoleById(id);

        public void CreateRole(string roleName) => roleRepository.CreateRole(roleName);

        public void UpdateRole(int id, string roleName) => roleRepository.UpdateRole(id, roleName);

        public void DeleteRole(int id) => roleRepository.DeleteRole(id);
    }
}

