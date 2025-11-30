using System.Text.Json.Serialization;

public class Book
{
    // Book title, serialized as "title"
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    // Book author, serialized as "author"
    [JsonPropertyName("author")]
    public string Author { get; set; } = string.Empty;

    // Year the book was published, serialized as "publicationYear"
    [JsonPropertyName("publicationYear")]
    public int PublicationYear { get; set; }

    // Default constructor
    public Book() { }

    // Constructor to create a book with all properties
    public Book(string title, string author, int publicationYear)
    {
        this.Title = title;
        this.Author = author;
        this.PublicationYear = publicationYear;
    }

    // Returns a readable string representation of the book
    public override string ToString()
    {
        return $"Title: {Title}, Author: {Author}, Publication Year: {PublicationYear}";
    }
}
