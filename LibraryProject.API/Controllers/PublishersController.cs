using LibraryProject.API.Common;
using LibraryProject.API.DTOs.Requests;
using LibraryProject.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryProject.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PublishersController : ControllerBase
    {
        private readonly IPublisherService publisherService;
        public PublishersController(IPublisherService _publisherService) => publisherService = _publisherService;

        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetAll()
        {
            var data = publisherService.GetAllPublishers();
            return Ok(ApiResponse<object>.Ok(data));
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public IActionResult GetById(int id)
        {
            var publisher = publisherService.GetPublisherById(id);
            if (publisher == null)
                return NotFound(ApiResponse.Fail($"Publisher with ID {id} not found."));
            return Ok(ApiResponse<object>.Ok(publisher));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Create([FromBody] CreatePublisherRequest request)
        {
            publisherService.CreatePublisher(request.Name, request.Address, request.Phone);
            return Ok(ApiResponse.Ok("Publisher created successfully."));
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Update(int id, [FromBody] UpdatePublisherRequest request)
        {
            publisherService.UpdatePublisher(id, request.Name, request.Address, request.Phone);
            return Ok(ApiResponse.Ok("Publisher updated successfully."));
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            publisherService.DeletePublisher(id);
            return Ok(ApiResponse.Ok("Publisher deleted successfully."));
        }
    }
}
