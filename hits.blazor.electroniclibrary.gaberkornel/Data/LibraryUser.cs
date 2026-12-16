using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace hits.blazor.electroniclibrary.gaberkornel.Data
{
    //Пользователь библиотеки, которому выдаются книги (читатели библиотеки)
    public class LibraryUser
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Введите ФИО")]
        public string FullName { get; set; } = "";

        [Required(ErrorMessage = "Введите E-mail")]
        [EmailAddress(ErrorMessage = "Введите корректный E-mail")]
        public string Email { get; set; } = "";

        public string Phone { get; set; } = "";

        public DateTime RegisteredAt { get; set; }

        //все выдачи этого читателя
        [IgnoreDataMember] //Чтобы не было циклической ссылки при сериализации в JSON
        public List<Loan> Loans { get; set; } = new();

        //сколько книг выдано этому читателю в данный момент
        public int ActiveLoansCount => Loans.Count(l => l.IsActive);

        //Сумма штрафов за просроченные книги
        public decimal Debt => Loans.Where(l => l.IsOverdue).Sum(l => l.Fine);
    }
}
