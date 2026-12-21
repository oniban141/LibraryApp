internal sealed record Book(int Id, string Title, string Author)
{
    public bool IsAvailable { get; set; } = true;
}

internal sealed class Library
{
    private readonly List<Book> books = new();
    /// <summary>Добавляет экземпляр книги.</summary>
    public void AddBook(Book book) => books.Add(book);
    /// <summary>Возвращает книгу по номеру или null.</summary>
    public Book? FindBook(int id) => books.Find(b => b.Id == id);
    /// <summary>Выдаёт доступную книгу и сообщает результат.</summary>
    public string BorrowBook(int id)
    {
        var book = FindBook(id);
        if (book is null) return "Книга не найдена";
        if (!book.IsAvailable) return "Уже выдана";
        book.IsAvailable = false;
        return "Выдана";
    }
    /// <summary>Принимает ранее выданную книгу и сообщает результат.</summary>
    public string ReturnBook(int id)
    {
        var book = FindBook(id);
        if (book is null) return "Книга не найдена";
        if (book.IsAvailable) return "Не выдавалась";
        book.IsAvailable = true;
        return "Возвращена";
    }
}

internal static class Program
{
    static int Main()
    {
        var library = new Library();
        library.AddBook(new Book(1, "Метель", "А. С. Пушкин"));
        library.AddBook(new Book(2, "Хамелеон", "А. П. Чехов"));
        int failures = 0;
        void Check(int id, Func<int,string> action, string expected, bool? state)
        {
            string result;
            try { result = action(id); }
            catch (NullReferenceException ex) { result = ex.GetType().Name; }
            var book = library.FindBook(id);
            bool ok = result == expected && book?.IsAvailable == state;
            if (!ok) failures++;
            Console.WriteLine($"{action.Method.Name}({id}) {book?.Title ?? "—"} | {result} | {book?.IsAvailable.ToString() ?? "null"} | {(ok ? "OK" : "FAIL")}");
        }
        Check(99, library.BorrowBook, "Книга не найдена", null);
        Check(1, library.BorrowBook, "Выдана", false);
        Check(1, library.BorrowBook, "Уже выдана", false);
        Check(2, library.ReturnBook, "Не выдавалась", true);
        Check(1, library.ReturnBook, "Возвращена", true);
        Check(99, library.ReturnBook, "Книга не найдена", null);
        return failures;
    }
}

