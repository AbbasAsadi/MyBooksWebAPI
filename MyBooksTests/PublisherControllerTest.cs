using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using MyBooks.ActionResults;
using MyBooks.Controller;
using MyBooks.Data;
using MyBooks.Data.Models;
using MyBooks.Data.Services;
using MyBooks.Data.ViewModels;
using MyBooks.Exception;

namespace MyBooksTest;

public class PublisherControllerTest
{
    private static readonly DbContextOptions<AppDbContext> DbContextOptions =
        new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "BookDbControllerTest")
            .Options;

    private AppDbContext _context;
    PublisherController publisherController;

    [OneTimeSetUp]
    public void Setup()
    {
        _context = new AppDbContext(DbContextOptions);
        _context.Database.EnsureCreated();

        SeedDatabase();

        publisherController =
            new PublisherController(
                new PublisherService(_context),
                new NullLogger<PublisherController>()
            );
    }

    [Test]
    public void HttpGet_GetAllPublishers_WithNoSortBy_WithNoSearchString_WithNoPageNumber_ReturnOk_Test()
    {
        var actionResult = publisherController.GetAllPublishers("", "", 1);
        Assert.That(actionResult, Is.TypeOf<OkObjectResult>());

        var actionResultData = (actionResult as OkObjectResult)?.Value as List<Publisher>;
        Assert.That(actionResultData?.First().Name, Is.EqualTo("Publisher 1"));
        Assert.That(actionResultData.Count, Is.EqualTo(5));
    }

    [Test]
    public void HttpGet_GetAllPublishers_WithNoSortBy_WithNoSearchString_WithPageNumber_ReturnOk_Test()
    {
        var actionResult = publisherController.GetAllPublishers("", "", 2);
        Assert.That(actionResult, Is.TypeOf<OkObjectResult>());

        var actionResultData = (actionResult as OkObjectResult)?.Value as List<Publisher>;
        Assert.That(actionResultData.Count, Is.EqualTo(1));
    }

    [Test]
    public void HttpGet_GetAllPublishers_WithNoSortBy_WithSearchString_WithNoPageNumber_ReturnOk_Test()
    {
        var result = publisherController.GetAllPublishers("", "3", 1);
        Assert.That(result, Is.TypeOf<OkObjectResult>());

        var actionResultData = (result as OkObjectResult)?.Value as List<Publisher>;
        Assert.That(actionResultData.Count, Is.EqualTo(1));
        Assert.That(actionResultData.First().Name, Is.EqualTo("Publisher 3"));
    }

    [Test]
    public void HttpGet_GetAllPublishers_WithSortBy_WithNoSearchString_WithNoPageNumber_ReturnOk_Test()
    {
        var result = publisherController.GetAllPublishers("name-desc", "", 1);
        Assert.That(result, Is.TypeOf<OkObjectResult>());

        var actionResultData = (result as OkObjectResult)?.Value as List<Publisher>;
        Assert.That(actionResultData.Count, Is.EqualTo(5));
        Assert.That(actionResultData.First().Name, Is.EqualTo("Publisher 6"));
    }

    [Test]
    public void HttpGet_GetPublisherById_WithNonExistentId_ReturnOk_Test()
    {
        var result = publisherController.GetPublisherById(10);
        Assert.That(result, Is.TypeOf<CustomActionResult>());
        Assert.That(result.Value, Is.Not.Null);
        Assert.That(result.Value.Publisher, Is.Null);
    }

    [Test]
    public void HttpGet_GetPublisherById_WithExistentId_ReturnOk_Test()
    {
        var result = publisherController.GetPublisherById(1);
        Assert.That(result, Is.TypeOf<CustomActionResult>());
        Assert.That(result.Value, Is.Not.Null);
        Assert.That(result.Value.Publisher.Name, Is.EqualTo("Publisher 1"));
    }

    [Test]
    public void HttpPost_AddPublisher_withException_Return_Ok_Test()
    {
        var newPublisher = new PublisherVM()
        {
            Name = "123 With Exception"
        };
        var result = publisherController.AddPublisher(newPublisher);
        Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
            // Throws.Exception.TypeOf<PublisherNameException>()
            //     .With
            //     .Message
            //     .EqualTo("Name starts with Number"));
    }

    [Test]
    public void HttpPost_AddPublisher_withoutException_Return_Ok_Test()
    {
        var newPublisher = new PublisherVM()
        {
            Name = "Without Exception"
        };
        var result = publisherController.AddPublisher(newPublisher);
        Assert.That(result, Is.TypeOf<CreatedResult>());
        Assert.That(result, Is.Not.Null);

        var actionResultData = (result as CreatedResult)?.Value as Publisher;
        Assert.That(actionResultData?.Name, Is.EqualTo("Without Exception"));
    }

    [Test]
    public void HttpGet_GetPublisherData_Test_ReturnOk_Test()
    {
        var result = publisherController.GetPublisherBooksWithAuthors(1);
        Assert.That(result, Is.TypeOf<OkObjectResult>());
        Assert.That(result, Is.Not.Null);

        var actionResultData = (result as OkObjectResult)?.Value as PublisherWithBookAndAuthorVM;
        Assert.That(actionResultData.Name, Is.EqualTo("Publisher 1"));
        Assert.That(actionResultData.BookAuthors,  Is.Empty);
    }

    [Test]
    public void HttpDelete_DeletePublisherById_ReturnOk_Test()
    {
        var actionResult = publisherController.DeletePublisherById(2);
        Assert.That(actionResult, Is.TypeOf<OkResult>());
    }

    [Test]
    public void HttpDelete_DeletePublisherById_ReturnNotFound_Test()
    {
        var actionResult = publisherController.DeletePublisherById(108);
        Assert.That(actionResult, Is.TypeOf<BadRequestObjectResult>());
    }



    private void SeedDatabase()
    {
        var publisher = new List<Publisher>()
        {
            new()
            {
                Id = 1,
                Name = "Publisher 1"
            },
            new()
            {
                Id = 2,
                Name = "Publisher 2"
            },
            new()
            {
                Id = 3,
                Name = "Publisher 3"
            },
            new()
            {
                Id = 4,
                Name = "Publisher 4"
            },
            new()
            {
                Id = 5,
                Name = "Publisher 5"
            },
            new()
            {
                Id = 6,
                Name = "Publisher 6"
            },
        };
        _context.Publishers.AddRange(publisher);
        _context.SaveChanges();
    }

    [OneTimeTearDown]
    public void TearDown()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}