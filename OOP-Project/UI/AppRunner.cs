// Main application runner for the Book Management system
public static class AppRunner
{
    // Holds the reference to the BookManager instance
    private static BookManager? _manager;

    // The main entry point of the application
    public static void RunApplication()
    {
        // Initializes the repository for data access
        var repository = new BookRepository();

        // Initializes the BookManager with the repository
        _manager = new BookManager(repository);

        bool running = true;

        // Main loop: displays menu and processes user input
        while (running)
        {
            Menu();

            // Reads the user's menu choice
            string? choice = Console.ReadLine();

            // Executes the corresponding action based on input
            switch (choice)
            {
                case "1":
                    AddBook();
                    break;
                case "2":
                    DisplayAllBooks();
                    break;
                case "3":
                    FindBookByTitle();
                    break;
                case "4":
                    _manager.SaveAll();
                    running = false;
                    break;
                default:
                    // Inform the user of invalid input
                    Console.WriteLine("Invalid choice. Try again.");
                    break;
            }

            // Pause before showing menu again
            if (running)
            {
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }
    }

    // Displays the main menu options
    private static void Menu()
    {
        Console.Clear();
        Console.WriteLine("1. Add New Book");
        Console.WriteLine("2. View All Books");
        Console.WriteLine("3. Find Book by Title");
        Console.WriteLine("4. Save and Exit");
        Console.Write("Select option: ");
    }

    // Prompts the user to enter book details and adds it via the manager
    private static void AddBook()
    {
        Console.Write("Title: ");
        string? title = Console.ReadLine();
        Console.Write("Author: ");
        string? author = Console.ReadLine();

        int year = 0;
        Console.Write("Publication Year: ");

        // Validate publication year input
        if (!int.TryParse(Console.ReadLine(), out year))
        {
            Console.WriteLine("Invalid format. Publication Year must be a number.");
            return;
        }

        if (year > 2025)
        {
            Console.WriteLine("Error: Publication year cannot be later than 2025.");
            return;
        }

        // Create and add the new book
        var newBook = new Book(title ?? string.Empty, author ?? string.Empty, year);
        _manager?.AddBook(newBook);
    }

    // Displays all books in the system
    private static void DisplayAllBooks()
    {
        if (_manager == null) return;

        var books = _manager.GetAllBooks();

        if (books.Count == 0)
        {
            Console.WriteLine("No books found.");
            return;
        }

        Console.WriteLine("\n--- List of Books ---");
        for (int i = 0; i < books.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {books[i]}");
        }
    }

    // Searches for a book by its title
    private static void FindBookByTitle()
    {
        Console.Write("Enter the Title of the book to find: ");
        string? title = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("Title cannot be empty.");
            return;
        }

        var book = _manager?.FindBookByTitle(title);

        if (book != null)
        {
            Console.WriteLine("\n--- Book Found ---");
            Console.WriteLine(book);
        }
    }
}
