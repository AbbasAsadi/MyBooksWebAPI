using Microsoft.IdentityModel.Tokens;
using MyBooks.Data.Models;
using MyBooks.Data.Paging;
using MyBooks.Data.Services.ViewModels;

namespace MyBooks.Data.Services;

public class PublisherService(AppDbContext context)
{
    public Publisher AddPublisher(PublisherVM publisher)
    {
        var _publisher = new Publisher
        {
            Name = publisher.Name,
        };
        context.Publishers.Add(_publisher);
        context.SaveChanges();

        return _publisher;
    }

    public Publisher? GetPublisherById(int publisherId) =>
        context.Publishers.FirstOrDefault(publisher => publisher.Id == publisherId);

    public PublisherWithBookAndAuthorVM GetPublisherData(int publisherId)
    {
        return context.Publishers.Where(publisher => publisher.Id == publisherId)
            .Select(publisher => new PublisherWithBookAndAuthorVM()
            {
                Name = publisher.Name,
                BookAuthors = publisher.Books.Select(book => new BookAuthorVM()
                {
                    BookName = book.Title,
                    BookAuthors = book.Book_Authors.Select(book_authors => book_authors.Author.FullName).ToList(),
                }).ToList()
            }).FirstOrDefault();
    }

    public void DeletePublisherById(int publisherId)
    {
        var publisher = context.Publishers.FirstOrDefault(publisher => publisher.Id == publisherId);
        if (publisher != null)
        {
            context.Publishers.Remove(publisher);
            context.SaveChanges();
        }
    }

    public List<Publisher> GetAllPublishers(string? sortBy, string? searchString, int page)
    {
        var allPublisher = context.Publishers
            .OrderBy(publisher => publisher.Name)
            .ToList();

        if (!string.IsNullOrEmpty(searchString))
        {
            allPublisher = allPublisher
                .Where(publisher =>
                    publisher.Name.Contains(
                        searchString,
                        StringComparison.CurrentCultureIgnoreCase
                    )
                ).ToList();
        }

        if (!string.IsNullOrEmpty(sortBy))
        {
            switch (sortBy)
            {
                case "name-desc":
                    allPublisher = allPublisher.OrderByDescending(publisher => publisher.Name).ToList();
                    break;
                default:
                    break;
            }
        }

        // Paging
        const int pageSize = 5;
        allPublisher = PaginatedList<Publisher>.Create(allPublisher.AsQueryable(), page, pageSize);

        return allPublisher;
    }
}