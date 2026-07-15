namespace MyBooks.Data.Models;

public class Author
{
    public int Id { get; init; }
    public string FullName { get; init; }

    //Navigation Properties
    public List<Book_Author> Book_Authors { get; init; }
}