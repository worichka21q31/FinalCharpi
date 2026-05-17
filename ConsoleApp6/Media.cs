namespace ConsoleApp6
{
    public abstract class Media
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int YearPublished { get; set; }
        public bool IsAvailable { get; private set; } = true;

        protected Media(string title, string author, int yearPublished)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Название не может быть пустым.", nameof(title));
            if (string.IsNullOrWhiteSpace(author))
                throw new ArgumentException("Автор не может быть пустым.", nameof(author));
            if (yearPublished < 1 || yearPublished > DateTime.Now.Year)
                throw new ArgumentOutOfRangeException(nameof(yearPublished), "Некорректный год публикации.");

            Title = title;
            Author = author;
            YearPublished = yearPublished;
        }
        public void Checkout()
        {
            if (!IsAvailable)
                throw new InvalidOperationException($"«{Title}» уже выдано и недоступно.");
            IsAvailable = false;
        }

        public void Return()
        {
            if (IsAvailable)
                throw new InvalidOperationException($"«{Title}» не было выдано.");
            IsAvailable = true;
        }

        public abstract override string ToString();
    }
}
