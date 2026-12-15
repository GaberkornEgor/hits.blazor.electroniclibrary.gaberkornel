using System.ComponentModel.DataAnnotations;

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
        public List<Book> Books { get; set; } = new();
    }
}
