using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp6
{
    public class MusicAlbum : Media
    {
        public string Artist { get; set; }
        public int TrackCount { get; set; }

        public MusicAlbum(string title, string author, int yearPublished, string artist, int trackCount)
            : base(title, author, yearPublished)
        {
            Artist = artist ?? throw new ArgumentNullException(nameof(artist));
            if (trackCount <= 0)
                throw new ArgumentOutOfRangeException(nameof(trackCount), "Количество треков должно быть положительным.");
            TrackCount = trackCount;
        }

        public override string ToString() =>
            $"[Альбом] «{Title}» — {Artist} ({YearPublished}) | Треков: {TrackCount} | " +
            $"Доступен: {(IsAvailable ? "Да" : "Нет")}";
    }
}
