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
  publisherService.AddPublisher(publisher);
  return Ok();
 }
}