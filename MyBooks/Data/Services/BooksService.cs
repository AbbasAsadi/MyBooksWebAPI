using MyBooks.Data.Models;
using MyBooks.Data.Services.ViewModels;

namespace MyBooks.Data.Services;

public class BooksService(AppDbContext _context)
{
    public void AddBook(BookVM book)
    {
        var _book = new Book
        {
            Title = book.Title,
            Description = book.Description,
            IsRead = book.IsRead,
            DateRead = book.IsRead ? book.DateRead.Value : null,
            Rate = book.IsRead ? book.Rate.Value : null,
            Genre = book.Genre,
            CoverUrl = book.CoverUrl,
            DateAdded = DateTime.Now,
            PublisherId = book.PublisherId,

        };
        _context.Books.Add(_book);
        _context.SaveChanges();

        foreach (var id in book.AuthorIds)
        {
            var _book_author = new Book_Author()
            {
                BookId = _book.Id,
                AuthorId = id
            };
            _context.Books_Authors.Add(_book_author);
            _context.SaveChanges();
        }
    }

    public List<Book> GetAllBooks() => _context.Books.ToList();

    public BookWithAuthorsVM? GetBookById(int bookId) =>
        _context.Books.Where(book => book.Id == bookId).Select<Book, BookWithAuthorsVM>(book =>
            new BookWithAuthorsVM()
            {
                Title = book.Title,
                Description = book.Description,
                IsRead = book.IsRead,
                DateRead = book.IsRead ? book.DateRead!.Value : null,
                Rate = book.IsRead ? book.Rate!.Value : null,
                Genre = book.Genre,
                CoverUrl = book.CoverUrl,
                PublisherName = book.Publisher.Name,
                AuthorNames = book.Book_Authors.Select(n => n.Author.FullName).ToList()
            }).FirstOrDefault();

    public Book? UpdateBookById(int bookId, BookVM book)
    {
        var _book = _GetBookById(bookId);
        if (_book == null) return _book;
        _book.Title = book.Title;
        _book.Description = book.Description;
        _book.IsRead = book.IsRead;
        if (book.DateRead != null) _book.DateRead = book.IsRead ? book.DateRead.Value : null;
        if (book.Rate != null) _book.Rate = book.IsRead ? book.Rate.Value : null;
        _book.Genre = book.Genre;
        _book.CoverUrl = book.CoverUrl;

        _context.SaveChanges();

        return _book;
    }

    public void DeleteBookById(int bookId)
    {
        var _book = _GetBookById(bookId);
        if (_book == null) return;
        _context.Books.Remove(_book);
        _context.SaveChanges();
    }

    private Book? _GetBookById(int bookId) => _context.Books.FirstOrDefault(book => book.Id == bookId);
}