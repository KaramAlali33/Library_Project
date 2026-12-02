using LibraryProject.API.Common;
using LibraryProject.API.DTOs.Requests;
using LibraryProject.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryProject.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthorsController : ControllerBase
    {
        private readonly IAuthorService authorService;
        public AuthorsController(IAuthorService _authorService) => authorService = _authorService;

        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetAll()
        {
            var data = authorService.GetAllAuthors();
            return Ok(ApiResponse<object>.Ok(data));
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public IActionResult GetById(int id)
        {
            var author = authorService.GetAuthorById(id);
            if (author == null)
                return NotFound(ApiResponse.Fail($"Author with ID {id} not found."));
            return Ok(ApiResponse<object>.Ok(author));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Create([FromBody] CreateAuthorRequest request)
        {
            authorService.CreateAuthor(request.Name, request.Biography);
            return Ok(ApiResponse.Ok("Author created successfully."));
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Update(int id, [FromBody] UpdateAuthorRequest request)
        {
            authorService.UpdateAuthor(id, request.Name, request.Biography);
            return Ok(ApiResponse.Ok("Author updated successfully."));
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            authorService.DeleteAuthor(id);
            return Ok(ApiResponse.Ok("Author deleted successfully."));
        }
    }
}
