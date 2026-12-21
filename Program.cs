class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public bool IsAvailable { get; set; } = true;
}

class Library
{
    private List<Book> books = new List<Book>();

    /// <summary>Добавляет книгу в библиотеку.</summary>
    public void AddBook(Book book)
    {
        books.Add(book);
    }

    /// <summary>Ищет книгу по номеру.</summary>
    public Book? FindBook(int id)
    {
        foreach (Book book in books)
        {
            if (book.Id == id) return book;
        }
        return null;
    }

    /// <summary>Выдаёт книгу, если она доступна.</summary>
    public string BorrowBook(int id)
    {
        Book? book = FindBook(id);
        if (book == null) return "Книга не найдена";
        if (!book.IsAvailable) return "Уже выдана";
        book.IsAvailable = false;
        return "Выдана";
    }

    /// <summary>Принимает книгу, которую ранее выдали.</summary>
    public string ReturnBook(int id)
    {
        Book? book = FindBook(id);
        if (book == null) return "Книга не найдена";
        if (book.IsAvailable) return "Не выдавалась";
        book.IsAvailable = true;
        return "Возвращена";
    }
}

class Program
{
    static void Main()
    {
        Library library = new Library();
        library.AddBook(new Book { Id = 1, Title = "Метель", Author = "А. С. Пушкин" });
        library.AddBook(new Book { Id = 2, Title = "Хамелеон", Author = "А. П. Чехов" });

        Console.WriteLine("Выдача книги 1: " + library.BorrowBook(1));
        Console.WriteLine("Повторная выдача книги 1: " + library.BorrowBook(1));
        Console.WriteLine("Возврат книги 2: " + library.ReturnBook(2));
        Console.WriteLine("Возврат книги 1: " + library.ReturnBook(1));
        Console.WriteLine("Выдача книги 99: " + library.BorrowBook(99));
        Console.WriteLine("Возврат книги 99: " + library.ReturnBook(99));
    }
}
