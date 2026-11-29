using System;

namespace LibraryApp.Models
{
    public class Loan
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int UserId { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string Status { get; set; }    // в БД только "Выдана" / "Возвращена"

        // Заполняются JOIN'ом в LoanRepository.
        public string BookTitle { get; set; }
        public string ReaderName { get; set; }

        // Просрочка вычисляется на лету и в БД не хранится (правка №4).
        public bool IsOverdue => ReturnDate == null && DueDate.Date < DateTime.Today;
        public string DisplayStatus => IsOverdue ? "Просрочена" : Status;
    }
}