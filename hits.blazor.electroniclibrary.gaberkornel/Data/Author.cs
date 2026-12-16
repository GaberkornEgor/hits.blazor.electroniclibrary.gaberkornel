using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace hits.blazor.electroniclibrary.gaberkornel.Data
{
    //Автор книги
    public class Author
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите ФИО автора")]
        public string FullName { get; set; } = "";

        public int? BirthYear { get; set; }

        //Книги этого автора
        [IgnoreDataMember] //Чтобы не было циклической ссылки при сериализации в JSON
        public List<Book> Books { get; set; } = new();
    }
}
