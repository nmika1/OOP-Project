try
{
    // Attempts to execute the main application logic.
    AppRunner.RunApplication();
}
catch (Exception ex)
{
    // If any error (Exception) occurs in the 'try' block, the code jumps here.

    Console.WriteLine($"A critical error occurred: {ex.Message}");
}

// მაგალითი  The Great Gatsby	F. Scott Fitzgerald	1925
