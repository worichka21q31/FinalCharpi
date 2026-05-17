using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp6
{
    public class Book : Media
    {
        public int Pages { get; set; }
        public string Genre { get; set; }

        public Book(string title, string author, int yearPublished, int pages, string genre)
            : base(title, author, yearPublished)
        {
            if (pages <= 0)
                throw new ArgumentOutOfRangeException(nameof(pages), "Количество страниц должно быть положительным.");
            Pages = pages;
            Genre = genre ?? throw new ArgumentNullException(nameof(genre));
        }

        public override string ToString() =>
            $"[Книга] «{Title}» — {Author} ({YearPublished}) | Жанр: {Genre} | Стр.: {Pages} | " +
            $"Доступна: {(IsAvailable ? "Да" : "Нет")}";
    }
}
