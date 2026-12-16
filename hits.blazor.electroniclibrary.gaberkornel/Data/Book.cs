using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace hits.blazor.electroniclibrary.gaberkornel.Data
{
    public class Book
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Введите название книги")]
        public string Title { get; set; } = "";

        [Range(1, int.MaxValue, ErrorMessage = "Выберите автора книги")]
        public int AuthorId { get; set; }
        [IgnoreDataMember] //Чтобы не было циклической ссылки при сериализации в JSON
        public Author Author { get; set; } = null!;

        [Range(1, 2100, ErrorMessage = "Введите год издания книги")]
        public int Year { get; set; }

        public string Genre { get; set; } = "";


        //Сколько экземпляров книги в библиотеке
        [Range(1,1000, ErrorMessage = "Количество экземпляров книги должно быть от 1 до 1000")]
        public int TotalCopies { get; set; } = 1;

        //Сколько экземпляров книги в данный момент в библиотеке (не выдано читателям)
        public int AvailableCopies { get; set; }

        //Все выдачи этой книги
        [IgnoreDataMember] //Чтобы не было циклической ссылки при сериализации в JSON
        public List<Loan> Loans { get; set; } = new();
    }
}
