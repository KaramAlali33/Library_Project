using LibraryProject.API.Common;
using LibraryProject.API.DTOs.Requests;
using LibraryProject.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryProject.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService bookService;
        private readonly IWebHostEnvironment env;
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

        public BooksController(IBookService _bookService, IWebHostEnvironment _env)
        {
            bookService = _bookService;
            env         = _env;
        }

        // ── Public queries ─────────────────────────────────────────

        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetAll()
            => Ok(ApiResponse<object>.Ok(bookService.GetAllBooks()));

        [HttpGet("{id}")]
        [AllowAnonymous]
        public IActionResult GetById(int id)
        {
            var book = bookService.GetBookById(id);
            if (book == null)
                return NotFound(ApiResponse.Fail($"Book with ID {id} not found."));
            return Ok(ApiResponse<object>.Ok(book));
        }

        [HttpGet("featured")]
        [AllowAnonymous]
        public IActionResult GetFeatured()
            => Ok(ApiResponse<object>.Ok(bookService.GetFeaturedBooks()));

        [HttpGet("new-arrivals")]
        [AllowAnonymous]
        public IActionResult GetNewArrivals([FromQuery] int limit = 8)
            => Ok(ApiResponse<object>.Ok(bookService.GetNewArrivals(limit)));

        [HttpGet("search")]
        [AllowAnonymous]
        public IActionResult Search([FromQuery] string? query, [FromQuery] int? categoryId)
            => Ok(ApiResponse<object>.Ok(bookService.SearchBooks(query ?? string.Empty, categoryId)));

        [HttpGet("{id}/authors")]
        [AllowAnonymous]
        public IActionResult GetBookAuthors(int id)
            => Ok(ApiResponse<object>.Ok(bookService.GetBookAuthors(id)));

        // ── Admin commands ─────────────────────────────────────────

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Create([FromBody] CreateBookRequest request)
        {
            var bookId = bookService.CreateBook(
                request.Title, request.Isbn, request.Description, request.CoverImage,
                request.PublicationYear, request.TotalCopies, request.IsFeatured,
                request.CategoryId, request.PublisherId);

            foreach (var authorId in request.AuthorIds)
                bookService.AddAuthorToBook(bookId, authorId);

            return Ok(ApiResponse<object>.Ok(new { bookId }, "Book created successfully."));
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Update(int id, [FromBody] UpdateBookRequest request)
        {
            bookService.UpdateBook(
                id, request.Title, request.Isbn, request.Description, request.CoverImage,
                request.PublicationYear, request.TotalCopies, request.AvailableCopies,
                request.IsFeatured, request.CategoryId, request.PublisherId);

            bookService.ClearBookAuthors(id);
            foreach (var authorId in request.AuthorIds)
                bookService.AddAuthorToBook(id, authorId);

            return Ok(ApiResponse.Ok("Book updated successfully."));
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var book = bookService.GetBookById(id);
            if (book == null)
                return NotFound(ApiResponse.Fail($"Book with ID {id} not found."));

            // Remove image from disk if present
            if (!string.IsNullOrWhiteSpace(book.CoverImage))
            {
                var webRoot = env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot");
                var imagePath = Path.Combine(webRoot, "images", "covers", book.CoverImage);
                if (System.IO.File.Exists(imagePath))
                {
                    try { System.IO.File.Delete(imagePath); } catch { /* ignore disk cleanup failure */ }
                }
            }

            bookService.ClearBookAuthors(id);
            bookService.DeleteBook(id);
            return Ok(ApiResponse.Ok("Book deleted successfully."));
        }

        [HttpPost("{id}/authors")]
        [Authorize(Roles = "Admin")]
        public IActionResult AddAuthor(int id, [FromBody] AddAuthorToBookRequest request)
        {
            bookService.AddAuthorToBook(id, request.AuthorId);
            return Ok(ApiResponse.Ok("Author added to book successfully."));
        }

        [HttpDelete("{id}/authors")]
        [Authorize(Roles = "Admin")]
        public IActionResult ClearAuthors(int id)
        {
            bookService.ClearBookAuthors(id);
            return Ok(ApiResponse.Ok("All authors removed from book."));
        }

        // ── Phase 6: Cover image upload ────────────────────────────

        /// <summary>
        /// POST /api/books/{id}/cover
        /// Upload a cover image for a book.
        /// Content-Type: multipart/form-data  |  field name: "file"
        /// Allowed: .jpg .jpeg .png .gif .webp — max 5 MB
        /// Returns: { coverUrl: "/images/covers/filename.jpg" }
        /// </summary>
        [HttpPost("{id}/cover")]
        [Authorize(Roles = "Admin")]
        [RequestSizeLimit(5 * 1024 * 1024)]
        public async Task<IActionResult> UploadCover(int id, IFormFile file)
        {
            // 1. Validate the book exists
            var book = bookService.GetBookById(id);
            if (book == null)
                return NotFound(ApiResponse.Fail($"Book with ID {id} not found."));

            // 2. Validate file presence
            if (file == null || file.Length == 0)
                return BadRequest(ApiResponse.Fail("No file was uploaded."));

            // 3. Validate file size
            if (file.Length > MaxFileSizeBytes)
                return BadRequest(ApiResponse.Fail("File size exceeds the 5 MB limit."));

            // 4. Validate extension
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
                return BadRequest(ApiResponse.Fail(
                    $"Invalid file type '{ext}'. Allowed: {string.Join(", ", AllowedExtensions)}"));

            // 5. Delete old cover file if it exists on disk
            var webRoot = env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot");
            if (!string.IsNullOrWhiteSpace(book.CoverImage))
            {
                var oldPath = Path.Combine(webRoot, "images", "covers", book.CoverImage);
                if (System.IO.File.Exists(oldPath))
                {
                    try { System.IO.File.Delete(oldPath); } catch { /* ignore disk cleanup failure */ }
                }
            }

            // 6. Build a unique filename: {id}_{guid}{ext}
            var fileName = $"{id}_{Guid.NewGuid():N}{ext}";
            var savePath = Path.Combine(webRoot, "images", "covers", fileName);

            // Ensure directory exists (safe guard)
            Directory.CreateDirectory(Path.GetDirectoryName(savePath)!);

            // 7. Save file to wwwroot/images/covers/
            await using (var stream = new FileStream(savePath, FileMode.Create))
                await file.CopyToAsync(stream);

            // 8. Update the book's cover image in the database (keep all other fields unchanged)
            bookService.UpdateBook(
                id,
                book.Title,
                book.Isbn,
                book.Description  ?? string.Empty,
                fileName,                                   // ← new filename only
                (int)(book.PublicationYear ?? 2000),
                (int)book.TotalCopies,
                (int)book.AvailableCopies,
                (int)(book.IsFeatured     ?? 0),
                (int)book.CategoryId,
                (int)book.PublisherId);

            var coverUrl = $"/images/covers/{fileName}";
            return Ok(ApiResponse<object>.Ok(
                new { coverUrl, fileName },
                "Cover image uploaded successfully."));
        }

        /// <summary>
        /// DELETE /api/books/{id}/cover
        /// Remove cover image from disk and clear DB field.
        /// </summary>
        [HttpDelete("{id}/cover")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteCover(int id)
        {
            var book = bookService.GetBookById(id);
            if (book == null)
                return NotFound(ApiResponse.Fail($"Book with ID {id} not found."));

            if (!string.IsNullOrWhiteSpace(book.CoverImage))
            {
                var webRoot = env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot");
                var oldPath = Path.Combine(webRoot, "images", "covers", book.CoverImage);
                if (System.IO.File.Exists(oldPath))
                {
                    try { System.IO.File.Delete(oldPath); } catch { }
                }

                bookService.UpdateBook(
                    id,
                    book.Title,
                    book.Isbn,
                    book.Description ?? string.Empty,
                    string.Empty,
                    (int)(book.PublicationYear ?? 2000),
                    (int)book.TotalCopies,
                    (int)book.AvailableCopies,
                    (int)(book.IsFeatured ?? 0),
                    (int)book.CategoryId,
                    (int)book.PublisherId);
            }

            return Ok(ApiResponse.Ok("Cover image removed successfully."));
        }
    }
}
