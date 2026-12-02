using LibraryProject.API.Common;
using LibraryProject.API.DTOs.Requests;
using LibraryProject.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryProject.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService categoryService;
        public CategoriesController(ICategoryService _categoryService) => categoryService = _categoryService;

        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetAll()
        {
            var data = categoryService.GetAllCategories();
            return Ok(ApiResponse<object>.Ok(data));
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public IActionResult GetById(int id)
        {
            var category = categoryService.GetCategoryById(id);
            if (category == null)
                return NotFound(ApiResponse.Fail($"Category with ID {id} not found."));
            return Ok(ApiResponse<object>.Ok(category));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Create([FromBody] CreateCategoryRequest request)
        {
            categoryService.CreateCategory(request.Name, request.Description);
            return Ok(ApiResponse.Ok("Category created successfully."));
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Update(int id, [FromBody] UpdateCategoryRequest request)
        {
            categoryService.UpdateCategory(id, request.Name, request.Description);
            return Ok(ApiResponse.Ok("Category updated successfully."));
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            categoryService.DeleteCategory(id);
            return Ok(ApiResponse.Ok("Category deleted successfully."));
        }
    }
}
