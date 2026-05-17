using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp6
{
    public class Movie : Media
    {
        public int DurationMinutes { get; set; }
        public string Director { get; set; }

        public Movie(string title, string author, int yearPublished, int durationMinutes, string director)
            : base(title, author, yearPublished)
        {
            if (durationMinutes <= 0)
                throw new ArgumentOutOfRangeException(nameof(durationMinutes), "Длительность должна быть положительной.");
            DurationMinutes = durationMinutes;
            Director = director ?? throw new ArgumentNullException(nameof(director));
        }

        public override string ToString() =>
            $"[Фильм] «{Title}» — {Author} ({YearPublished}) | Реж.: {Director} | " +
            $"Длит.: {DurationMinutes} мин. | Доступен: {(IsAvailable ? "Да" : "Нет")}";
    }
}
