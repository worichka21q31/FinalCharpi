using System.Text;
using System.Text.Json;

namespace ConsoleApp6
{
    public class DuplicateTitleException : Exception
    {
        public DuplicateTitleException(string title)
            : base($"Элемент с названием «{title}» уже существует в библиотеке.") { }
    }
    public class MediaNotFoundException : Exception
    {
        public MediaNotFoundException(string title)
            : base($"Элемент с названием «{title}» не найден в библиотеке.") { }
    }
    public class Library<T> : IMediaManager<T> where T : Media
    {
        private readonly List<T> _items = new();
        private readonly Dictionary<string, T> _index = new(StringComparer.OrdinalIgnoreCase);

        public string Name { get; }

        public Library(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя библиотеки не может быть пустым.", nameof(name));
            Name = name;
        }
        public void Add(T item)
        {
            ArgumentNullException.ThrowIfNull(item);

            if (_index.ContainsKey(item.Title))
                throw new DuplicateTitleException(item.Title);

            _items.Add(item);
            _index[item.Title] = item;
        }

        public bool Remove(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Название не может быть пустым.", nameof(title));

            if (!_index.TryGetValue(title, out var item))
                throw new MediaNotFoundException(title);

            _items.Remove(item);
            _index.Remove(title);
            return true;
        }

        public T FindByTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Название не может быть пустым.", nameof(title));

            if (!_index.TryGetValue(title, out var item))
                throw new MediaNotFoundException(title);

            return item;
        }

        public IEnumerable<T> FilterByYear(int year) =>
            _items.Where(i => i.YearPublished == year);

        public IEnumerable<T> GetAllAvailable() =>
            _items.Where(i => i.IsAvailable);
        public IEnumerable<T> GetAllUnavailable() =>
            _items.Where(i => !i.IsAvailable);

        public IEnumerable<T> FilterAfterYear(int year) =>
            _items.Where(i => i.YearPublished > year).OrderBy(i => i.YearPublished);
        public IEnumerable<T> FilterBeforeYear(int year) =>
            _items.Where(i => i.YearPublished <= year).OrderBy(i => i.YearPublished);

        public IEnumerable<T> SearchByAuthor(string authorPart) =>
            _items.Where(i => i.Author.Contains(authorPart, StringComparison.OrdinalIgnoreCase));

        public int Count => _items.Count;

        public void Checkout(string title)
        {
            var item = FindByTitle(title); 
            item.Checkout();             
        }
        public void Return(string title)
        {
            var item = FindByTitle(title);
            item.Return();
        }
        public void PrintAll()
        {
            Console.WriteLine($"\nБиблиотека «{Name}» [{_items.Count} эл.]");
            if (_items.Count == 0)
            {
                Console.WriteLine("  (пусто)");
                return;
            }
            foreach (var item in _items)
                Console.WriteLine("  " + item);
        }

        public void ExportToJson(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Путь к файлу не может быть пустым.", nameof(filePath));

            var options = new JsonSerializerOptions { WriteIndented = true };
            var data = _items.Select(item => new
            {
                Type = item.GetType().Name,
                item.Title,
                item.Author,
                item.YearPublished,
                item.IsAvailable,
                Extra = item switch
                {
                    Book b => (object)new { b.Pages, b.Genre },
                    Movie m => (object)new { m.DurationMinutes, m.Director },
                    MusicAlbum a => (object)new { a.Artist, a.TrackCount },
                    _ => null
                }
            });

            string json = JsonSerializer.Serialize(data, options);
            File.WriteAllText(filePath, json, Encoding.UTF8);
            Console.WriteLine($"Экспорт в JSON завершён: {filePath}");
        }

    }
}
