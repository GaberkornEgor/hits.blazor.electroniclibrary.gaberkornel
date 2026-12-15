namespace hits.blazor.electroniclibrary.gaberkornel.Data
{
    //Выдача книги читателю(какую и на какой срок)
    public class Loan
    {
        public int Id { get; set; }

        public int BookId { get; set; }
        public Book Book { get; set; } = null!;

        public int LibraryUserId { get; set; }
        public LibraryUser LibraryUser { get; set; } = null!;

        public DateTime IssuedAt { get; set; } //когда выдана книга
        public DateTime DueDate { get; set; } //когда книга должна быть возвращена
        public DateTime? ReturnedAt { get; set; } //когда книга была возвращена (null, если не возвращена)

        //Где книга находится в данный момент: в библиотеке или у читателя
        public bool IsActive => ReturnedAt == null;

        //Сколько дней просрочена книга (если вернули считаем до дня возврата)
        public int DaysOverdue
        {
            get
            {
                var end = ReturnedAt ?? DateTime.Today;
                var overdueDays = (end - DueDate).Days;
                return overdueDays > 0 ? overdueDays : 0;
            }
        }

        //Книга не возвращена и просрочена
        public bool IsOverdue => IsActive && DaysOverdue > 0;

        //Штраф за просрочку
        public decimal Fine => DaysOverdue * LibraryRules.FinePerDay; 
    }
}
