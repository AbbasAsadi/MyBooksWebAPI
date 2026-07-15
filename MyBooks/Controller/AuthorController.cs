using Microsoft.AspNetCore.Mvc;
using MyBooks.Data.Services;
using MyBooks.Data.Services.ViewModels;

namespace MyBooks.Controller;

[Route("api/[controller]")]
[ApiController]
public class AuthorController(AuthorService authorService) : ControllerBase
{
    [HttpPost("add-author")]
    public IActionResult AddBook([FromBody] AuthorVM author)
    {
        authorService.AddAuthor(author);
        return Ok();
    }

    [HttpGet("get-author-with-books-by-id/{id}")]
    public IActionResult GetAuthorWithBooks(int id)
    {
        var response = authorService.GetAuthorWithBookVM(id);
        return Ok(response);
    }
}