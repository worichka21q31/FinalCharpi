using ConsoleApp6;

class Program
{
    static void Main(string[] args)
    {
        // Создание библиотек
        var bookLib = new Library<Book>("Книжный фонд");
        var movieLib = new Library<Movie>("Видеотека");

        bookLib.Add(new Book("Мастер и Маргарита", "Михаил Булгаков", 1967, 480, "Роман"));
        bookLib.Add(new Book("Преступление и наказание", "Фёдор Достоевский", 1866, 574, "Роман"));
        bookLib.Add(new Book("1984", "Джордж Оруэлл", 1949, 328, "Антиутопия"));
        bookLib.Add(new Book("Дюна", "Фрэнк Герберт", 1965, 688, "Фантастика"));

        movieLib.Add(new Movie("Побег из Шоушенка", "Фрэнк Дарабонт", 1994, 142, "Фрэнк Дарабонт"));
        movieLib.Add(new Movie("Интерстеллар", "Кристофер Нолан", 2014, 169, "Кристофер Нолан"));
        movieLib.Add(new Movie("Матрица", "Вачовски", 1999, 136, "Лана и Лилли Вачовски"));

        // Вывод всех книг
        bookLib.PrintAll();

        // Книги после 1960 года
        Console.WriteLine("\nКниги после 1960 года:");
        foreach (var b in bookLib.FilterAfterYear(1960))
            Console.WriteLine("  " + b);

        // Фильмы по длительности
        Console.WriteLine("\nФильмы по длительности:");
        foreach (var m in movieLib.GetAllAvailable().OrderByDescending(m => m.DurationMinutes))
            Console.WriteLine($"  {m.Title} - {m.DurationMinutes} мин.");

        // Выдача и возврат
        bookLib.Checkout("1984");
        Console.WriteLine("\nНедоступные книги:");
        foreach (var b in bookLib.GetAllUnavailable())
            Console.WriteLine("  " + b);
        bookLib.Return("1984");

        // Обработка ошибок
        Console.WriteLine("\nОшибки:");
        Try(() => bookLib.Add(new Book("1984", "Другой автор", 2000, 100, "Жанр")));  // дубликат
        Try(() => bookLib.FindByTitle("Несуществующая книга"));                        // не найдена
        Try(() => { bookLib.Checkout("1984"); bookLib.Checkout("1984"); });            // двойная выдача

        // Удаление и экспорт
        bookLib.Remove("Дюна");
        bookLib.PrintAll();
        bookLib.ExportToJson("books.json");
    }

    static void Try(Action action)
    {
        try { action(); }
        catch (Exception ex) { Console.WriteLine(ex.Message); }
    }
}