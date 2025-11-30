using System.Text.Json;

public class BookRepository
{
    // Directory where JSON file is stored
    private const string DataDirectory = "BookData";
    private readonly string _filePath = Path.Combine(DataDirectory, "books.json");

    // Constructor creates data directory if it doesn't exist
    public BookRepository()
    {
        Directory.CreateDirectory(DataDirectory);
    }

    // Loads list of books from the JSON file
    public List<Book> Load()
    {
        if (File.Exists(_filePath))
        {
            try
            {
                // Read JSON content as string
                string jsonString = File.ReadAllText(_filePath);

                if (!string.IsNullOrWhiteSpace(jsonString))
                {
                    // Deserialize JSON to list of books
                    var loadedBooks = JsonSerializer.Deserialize<List<Book>>(jsonString);
                    return loadedBooks ?? new List<Book>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading data. Starting new list. ({ex.Message})");
            }
        }

        // Return empty list if file doesn't exist or is empty
        return new List<Book>();
    }

    // Saves list of books to JSON file
    public void Save(List<Book> books)
    {
        try
        {
            // Serialize list of books to JSON with indentation
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(books, options);

            // Write JSON string to file
            File.WriteAllText(_filePath, jsonString);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving data: {ex.Message}");
        }
    }
}
