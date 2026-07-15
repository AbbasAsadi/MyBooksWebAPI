using Microsoft.AspNetCore.Mvc;
using MyBooks.Data.Services;
using MyBooks.Data.Services.ViewModels;

namespace MyBooks.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController(BooksService booksService) : ControllerBase
    {
        [HttpPost("add-book")]
        public IActionResult AddBook([FromBody] BookVM book)
        {
            booksService.AddBook(book);
            return Ok();
        }

        [HttpGet("get-all-books")]
        public IActionResult GetAllBooks()
        {
            var allBooks = booksService.GetAllBooks();
            return Ok(allBooks);
        }

        [HttpGet("get-book/{id}")]
        public IActionResult GetBookById(int id)
        {
            var book = booksService.GetBookById(id);
            return Ok(book);
        }

        [HttpPut("update-book/{id}")]
        public IActionResult UpdateBook(int id, [FromBody] BookVM book)
        {
            var updateBookById = booksService.UpdateBookById(id, book);
            return Ok(updateBookById);
        }

        [HttpDelete("delete-book/{id}")]
        public IActionResult DeleteBookById(int id)
        {
            booksService.DeleteBookById(id);
            return Ok();
        }
    }
}