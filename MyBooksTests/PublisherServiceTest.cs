using Microsoft.EntityFrameworkCore;
using MyBooks.Data;
using MyBooks.Data.Models;
using MyBooks.Data.Services;
using MyBooks.Data.ViewModels;
using MyBooks.Exception;
using NUnit.Framework;

namespace MyBooksTest;

public class PublisherServiceTest
{
    private static DbContextOptions<AppDbContext> dbContextOptions = new DbContextOptionsBuilder<AppDbContext>()
        .UseInMemoryDatabase(databaseName: "BookDbTest")
        .Options;

    private AppDbContext _context;
    PublisherService publisherService;

    [OneTimeSetUp]
    public void Setup()
    {
        _context = new AppDbContext(dbContextOptions);
        _context.Database.EnsureCreated();

        SeedDatabase();
        publisherService = new PublisherService(_context);
    }

    [Test]
    public void GetAllPublishers_WithNoSortBy_WithNoSearchString_WithNoPageNumber()
    {
        var result = publisherService.GetAllPublishers("", "", null);
        Assert.That(result.Count, Is.EqualTo(5));
    }

    [Test]
    public void GetAllPublishers_WithNoSortBy_WithNoSearchString_WithPageNumber()
    {
        var result = publisherService.GetAllPublishers("", "", 2);
        Assert.That(result.Count, Is.EqualTo(1));
    }

    [Test]
    public void GetAllPublishers_WithNoSortBy_WithSearchString_WithNoPageNumber()
    {
        var result = publisherService.GetAllPublishers("", "3", null);
        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result.First().Name, Is.EqualTo("Publisher 3"));
    }

    [Test]
    public void GetAllPublishers_WithSortBy_WithNoSearchString_WithNoPageNumber()
    {
        var result = publisherService.GetAllPublishers("name-desc", "", null);
        Assert.That(result.Count, Is.EqualTo(5));
        Assert.That(result.First().Name, Is.EqualTo("Publisher 6"));
    }

    [Test]
    public void GetPublisherById_WithNonExistentId()
    {
        var result = publisherService.GetPublisherById(10);
        Assert.That(result, Is.Null);
    }

    [Test]
    public void GetPublisherById_WithExistentId()
    {
        var result = publisherService.GetPublisherById(1);
        Assert.That(result.Name, Is.EqualTo("Publisher 1"));
    }

    [Test]
    public void AddPublisher_withException_Test()
    {
        var newPublisher = new PublisherVM()
        {
            Name = "123 With Exception"
        };
        Assert.That(() => publisherService.AddPublisher(newPublisher),
            Throws.Exception.TypeOf<PublisherNameException>()
                .With
                .Message
                .EqualTo("Name starts with Number"));
    }

    [Test]
    public void AddPublisher_withoutException_Test()
    {
        var newPublisher = new PublisherVM()
        {
            Name = "Without Exception"
        };
        var result = publisherService.AddPublisher(newPublisher);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Name, Is.EqualTo("Without Exception"));
        // Assert.That(result.Id, Is.Not.Null);
    }

    [Test]
    public void GetPublisherData_Test()
    {
        var result = publisherService.GetPublisherData(1);
        Assert.That(result.Name, Is.EqualTo("Publisher 1"));
        Assert.That(result.BookAuthors,  Is.Not.Empty);
        Assert.That(result.BookAuthors.Count, Is.GreaterThan(0));

        Assert.That(result.BookAuthors.OrderBy(n => n.BookName).FirstOrDefault()?.BookName, Is.EqualTo("Book 1 Title"));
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

        var author = new List<Author>()
        {
            new()
            {
                Id = 1,
                FullName = "Author 1"
            },
            new()
            {
                Id = 2,
                FullName = "Author 2"
            }
        };
        _context.Authors.AddRange(author);
        var books = new List<Book>()
        {
            new()
            {
                Id = 1,
                Title = "Book 1 Title",
                Description = "Book 1 Description",
                IsRead = false,
                Genre = "Genre",
                CoverUrl = "https://...",
                DateAdded = DateTime.Now.AddDays(-10),
                PublisherId = 1,
            },
            new()
            {
                Id = 2,
                Title = "Book 2 Title",
                Description = "Book 2 Description",
                IsRead = false,
                Genre = "Genre",
                CoverUrl = "https://...",
                DateAdded = DateTime.Now.AddDays(-5),
                PublisherId = 1,
            },
        };
        _context.Books.AddRange(books);

        var book_authors = new List<Book_Author>()
        {
            new()
            {
                Id = 1,
                BookId = 1,
                AuthorId = 1
            },
            new()
            {
                Id = 2,
                BookId = 1,
                AuthorId = 2
            },
            new()
            {
                Id = 3,
                BookId = 2,
                AuthorId = 2
            },
        };
        _context.Books_Authors.AddRange(book_authors);

        _context.SaveChanges();
    }

    [OneTimeTearDown]
    public void TearDown()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}