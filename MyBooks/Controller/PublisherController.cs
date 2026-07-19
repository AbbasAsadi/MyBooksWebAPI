using Microsoft.AspNetCore.Mvc;
using MyBooks.ActionResults;
using MyBooks.Data.Services;
using MyBooks.Data.ViewModels;
using MyBooks.Exception;

namespace MyBooks.Controller;

[Route("api/[controller]")]
[ApiController]
public class PublisherController(PublisherService publisherService, ILogger<PublisherController> _logger)
    : ControllerBase
{
    [HttpPost("add-publisher")]
    public IActionResult AddPublisher([FromBody] PublisherVM publisher)
    {
        try
        {
            var newPublisher = publisherService.AddPublisher(publisher);
            return Created(nameof(AddPublisher), newPublisher);
        }
        catch (PublisherNameException e)
        {
            return BadRequest($"{e.Message}, Publisher name:  {e.PublisherName}");
        }
        catch (System.Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpGet("get-publisher-books-with-authors/{publisherId}")]
    public IActionResult GetPublisherBooksWithAuthors([FromRoute] int publisherId)
    {
        var response = publisherService.GetPublisherData(publisherId);
        return Ok(response);
    }

    [HttpGet("get-publisher-id/{publisherId}")]
    public CustomActionResult GetPublisherById([FromRoute] int publisherId)
    {
        var response = publisherService.GetPublisherById(publisherId);
        if (response == null)
        {
            var responseObj = new CustomActionResultVM
            {
                Exception = new System.Exception("No publisher with id: " + publisherId),
            };
            return new CustomActionResult(responseObj);
        }
        else
        {
            var responseObj = new CustomActionResultVM
            {
                Publisher = response
            };
            return new CustomActionResult(responseObj);
        }
    }

    [HttpDelete("delete-publisher-by-id/{publisherId}")]
    public IActionResult DeletePublisherById(int publisherId)
    {
        try
        {
            publisherService.DeletePublisherById(publisherId);
            return Ok();
        }
        catch (System.Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpGet("get-all-publishers")]
    public IActionResult GetAllPublishers(string? sortBy, string? searchString, int page)
    {
        try
        {
            _logger.LogInformation("Getting all publishers");
            var result = publisherService.GetAllPublishers(sortBy, searchString, page);
            return Ok(result);
        }
        catch (System.Exception e)
        {
            return BadRequest("Sorry, We could not load the publishers");
        }
    }
}