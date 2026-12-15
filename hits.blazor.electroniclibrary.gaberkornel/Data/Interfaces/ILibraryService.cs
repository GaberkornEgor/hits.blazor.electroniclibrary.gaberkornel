namespace hits.blazor.electroniclibrary.gaberkornel.Data.Interfaces
{
    //Все сервисы библиотеки (книги, авторы, читатели, выдачи, возвраты, штрафы и т.д.) должны реализовывать этот интерфейс
    public interface ILibraryService
    {
        //Книги
        Task<List<Book>> SearchBooksAsync(string? query, bool onlyAvailable);
        Task<Book> GetBookAsync(int id);
        Task SaveBookAsync(Book book);
        Task<bool> DeleteBookAsync(int id);

        //Авторы
        Task<List<Author>> GetAuthorsAsync();
        Task<Author> GetAuthorAsync(int id);
        Task SaveAuthorAsync(Author author);
        Task<bool> DeleteAuthorAsync(int id);

        //Читатели
        Task<List<LibraryUser>> GetUsersAsync();
        Task<LibraryUser> GetUserAsync(int id);
        Task SaveUserAsync(LibraryUser user);

        //Выдачи и возвраты(IssueBookAsync возращает null, если все хорошо, иначе текст ошибки)
        Task<string?> IssueBookAsync(int bookId, int userId);
        Task ReturnBookAsync(int loanId);
        Task<List<Loan>> GetLoansAsync(bool onlyActive);

        //Задолжности
        Task<List<Loan>> GetDebtsAsync();
    }
}
