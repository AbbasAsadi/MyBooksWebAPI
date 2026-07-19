using System.Runtime.Serialization;

namespace MyBooks.Exception;

public class PublisherNameException(string message, string publisherName) : System.Exception(message)
{
    private string _message = message;
    public readonly string PublisherName = publisherName;
}