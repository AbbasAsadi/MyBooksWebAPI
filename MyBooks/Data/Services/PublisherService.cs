using MyBooks.Data.Models;
using MyBooks.Data.Services.ViewModels;

namespace MyBooks.Data.Services;

public class PublisherService(AppDbContext context)
{
    public void AddPublisher(PublisherVM publisher)
    {
        var _publisher = new Publisher
        {
            Name = publisher.Name,
        };
        context.Publishers.Add(_publisher);
        context.SaveChanges();
    }

}