// Manages books collection and repository
public class BookManager
{
    private readonly BookRepository _repository;
    private List<Book> _books;

    public BookManager(BookRepository repository)
    {
        _repository = repository;
        _books = _repository.Load();
    }
    // Initialize manager and load books

    // Adds a new book after validation
    public void AddBook(Book book)
    {
        if (string.IsNullOrWhiteSpace(book.Title) || string.IsNullOrWhiteSpace(book.Author))
        {
            Console.WriteLine("Error: Title and author cannot be empty.");
            return;
        }

        _books.Add(book);
        Console.WriteLine($"Book '{book.Title}' added.");
        _repository.Save(_books);
    }
    // Validate and save book

    // Finds a book by title
    public Book? FindBookByTitle(string title)
    {
        var book = _books.FirstOrDefault(b =>
            b.Title.Equals(title, StringComparison.OrdinalIgnoreCase));

        if (book == null)
        {
            Console.WriteLine($"Book with title '{title}' not found.");
        }
        return book;
    }
    // Search book and notify if not found

    // Returns all books
    public List<Book> GetAllBooks()
    {
        return _books;
    }

    // Saves all books to repository
    public void SaveAll()
    {
        _repository.Save(_books);
    }
    // Return list and save all books
}
