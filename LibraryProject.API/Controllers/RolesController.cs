using LibraryProject.API.Common;
using LibraryProject.API.DTOs.Requests;
using LibraryProject.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryProject.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class RolesController : ControllerBase
    {
        private readonly IRoleService roleService;
        public RolesController(IRoleService _roleService) => roleService = _roleService;

        [HttpGet]
        public IActionResult GetAll()
        {
            var data = roleService.GetAllRoles();
            return Ok(ApiResponse<object>.Ok(data));
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var role = roleService.GetRoleById(id);
            if (role == null)
                return NotFound(ApiResponse.Fail($"Role with ID {id} not found."));
            return Ok(ApiResponse<object>.Ok(role));
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateRoleRequest request)
        {
            roleService.CreateRole(request.RoleName);
            return Ok(ApiResponse.Ok("Role created successfully."));
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] UpdateRoleRequest request)
        {
            roleService.UpdateRole(id, request.RoleName);
            return Ok(ApiResponse.Ok("Role updated successfully."));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            roleService.DeleteRole(id);
            return Ok(ApiResponse.Ok("Role deleted successfully."));
        }
    }
}
