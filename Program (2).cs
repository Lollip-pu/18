// 5 задание
class BookAlreadyTakenException : Exception
{
    public BookAlreadyTakenException(string bookName, string reader)
        : base($"Книга \"{bookName}\" уже у {reader}!")
    {
    }
}

class Library
{
    private string takenBook = null;
    private string currentReader = null;

    public void TakeBook(string bookName, string reader)
    {
        if (takenBook != null)
            throw new BookAlreadyTakenException(bookName, currentReader);

        takenBook = bookName;
        currentReader = reader;
        Console.WriteLine($"{reader} берёт \"{bookName}\"");
    }

    public void ReturnBook()
    {
        if (takenBook != null)
        {
            Console.WriteLine($"{currentReader} возвращает книгу");
            takenBook = null;
            currentReader = null;
        }
    }
}

class Program
{
    static void Main()
    {
        Library library = new Library();

        Console.WriteLine("Анна берёт \"Война и мир\"");
        library.TakeBook("Война и мир", "Анна");

        Console.WriteLine("\nПётр пытается взять \"Война и мир\"");
        try
        {
            library.TakeBook("Война и мир", "Пётр");
        }
        catch (BookAlreadyTakenException e)
        {
            Console.WriteLine($"Ошибка: {e.Message}");
        }

        Console.WriteLine("\nПётр возвращает книгу");
        library.ReturnBook();

        Console.WriteLine("\nТеперь можно брать");
        library.TakeBook("Война и мир", "Пётр");
    }
}