using Microsoft.AspNetCore.Mvc;
using MyBooks.Data.Services;
using MyBooks.Data.Services.ViewModels;

namespace MyBooks.Controller;

[Route("api/[controller]")]
[ApiController]
public class PublisherController(PublisherService publisherService) : ControllerBase
{
    [HttpPost("add-publisher")]
    public IActionResult AddBook([FromBody] PublisherVM publisher)
    {
        var newPublisher = publisherService.AddPublisher(publisher);
        return Created(nameof(AddBook), newPublisher);
    }

    [HttpGet("get-publisher-books-with-authors/{publisherId}")]
    public IActionResult GetPublisherBooksWithAuthors([FromRoute] int publisherId)
    {
        var response = publisherService.GetPublisherData(publisherId);
        return Ok(response);
    }

    [HttpGet("get-publisher-id/{publisherId}")]
    public IActionResult GetPublisherById([FromRoute] int publisherId)
    {
        var response = publisherService.GetPublisherById(publisherId);
        if (response == null)
            return NotFound();
        return Ok(response);
    }

    [HttpDelete("delete-publisher-by-id/{publisherId}")]
    public IActionResult DeletePublisherById(int publisherId)
    {
        publisherService.DeletePublisherById(publisherId);
        return Ok();
    }
}