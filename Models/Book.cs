using System;

namespace LibraryApp.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int AuthorId { get; set; }
        public int GenreId { get; set; }
        public int? PublishYear { get; set; }
        public string ISBN { get; set; }
        public string Description { get; set; }
        public string CoverPath { get; set; }
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public DateTime CreatedAt { get; set; }

        // Заполняются JOIN'ом в BookRepository — для колонок таблицы.
        public string AuthorName { get; set; }
        public string GenreName { get; set; }
    }
}