using MyBooks.Data.Models;
using MyBooks.Data.Services.ViewModels;

namespace MyBooks.Data.Services;

public class AuthorService(AppDbContext context)
{
    public void AddAuthor(AuthorVM author)
    {
        var _author = new Author
        {
            FullName = author.FullName,
        };
        context.Authors.Add(_author);
        context.SaveChanges();
    }

}