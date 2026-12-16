using System.ComponentModel.DataAnnotations;

namespace hits.blazor.electroniclibrary.gaberkornel.Data

{
    //Данные формы выдачи книги (нужен только выбранный читатель)
    public class IssueModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Выберите читателя")]
        public int LibraryUserId { get; set; }
    }
}
