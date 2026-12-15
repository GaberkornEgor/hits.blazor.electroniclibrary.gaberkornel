using hits.blazor.electroniclibrary.gaberkornel.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace hits.blazor.electroniclibrary.gaberkornel.Data.Services
{
    //Реализация библиотеки
    public class LibraryService(ApplicationDbContext context) : ILibraryService
    {
        //Книги

        //Поиск по названию, автору, жанру и тд
        public async Task<List<Book>> SearchBooksAsync(string? query, bool onlyAvailable)
        {
            var books = context.Books.Include(b => b.Author).AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(query))
            {
                query = query.Trim();
                books = books.Where(b => b.Title.Contains(query)
                                      || b.Author.FullName.Contains(query)
                                      || b.Genre.Contains(query)
                                      || b.Isbn.Contains(query));
            }

            if (onlyAvailable)
            {
                books = books.Where(b => b.AvailableCopies > 0);
            }

            return await books.OrderBy(b => b.Title).ToListAsync();
        }

        public async Task<Book> GetBookAsync(int id)
        {
            return await context.Books.Include(b => b.Author).AsNoTracking().FirstAsync(b => b.Id == id);
        }

        //Добавляет новую книгу (Id == 0) или меняет существующую
        public async Task SaveBookAsync(Book book)
        {
            if (book.Id == 0)
            {
                //Новая книга: все экземпляры сначала лежат в библиотеке
                book.AvailableCopies = book.TotalCopies;
                await context.Books.AddAsync(book);
            }
            else
            {
                var old = await context.Books.FirstAsync(b => b.Id == book.Id);

                //Сколько экземпляров сейчас на руках
                int onHands = old.TotalCopies - old.AvailableCopies;

                old.Title = book.Title;
                old.AuthorId = book.AuthorId;
                old.Year = book.Year;
                old.Genre = book.Genre;
                old.Isbn = book.Isbn;

                //Общее число не может стать меньше, чем книг на руках
                old.TotalCopies = Math.Max(book.TotalCopies, onHands);
                old.AvailableCopies = old.TotalCopies - onHands;
            }
            await context.SaveChangesAsync();
        }

        //Удаляет книгу, если по ней есть выдачи - не удаляет и возвращает false
        public async Task<bool> DeleteBookAsync(int id)
        {
            if (await context.Loans.AnyAsync(l => l.BookId == id))
            {
                return false;
            }
            var book = await context.Books.FirstAsync(b => b.Id == id);
            context.Books.Remove(book);
            await context.SaveChangesAsync();
            return true;
        }

        //Авторы

        public async Task<List<Author>> GetAuthorsAsync()
        {
            return await context.Authors.Include(a => a.Books).AsNoTracking().OrderBy(a => a.FullName).ToListAsync();
        }

        public async Task<Author> GetAuthorAsync(int id)
        {
            return await context.Authors.AsNoTracking().FirstAsync(a => a.Id == id);
        }

        public async Task SaveAuthorAsync(Author author)
        {
            if (author.Id == 0)
            {
                await context.Authors.AddAsync(author);
            }
            else
            {
                var old = await context.Authors.FirstAsync(a => a.Id == author.Id);
                old.FullName = author.FullName;
                old.BirthYear = author.BirthYear;
            }
            await context.SaveChangesAsync();
        }

        //Удаляет автора, если у него есть книги - не удаляет и возвращает false
        public async Task<bool> DeleteAuthorAsync(int id)
        {
            if (await context.Books.AnyAsync(b => b.AuthorId == id))
            {
                return false;
            }
            var author = await context.Authors.FirstAsync(a => a.Id == id);
            context.Authors.Remove(author);
            await context.SaveChangesAsync();
            return true;
        }

        //Читатели

        //Выгружаем вместе с выдачами, чтобы посчитать книги на руках и долг
        public async Task<List<LibraryUser>> GetUsersAsync()
        {
            return await context.LibraryUsers.Include(u => u.Loans).AsNoTracking().OrderBy(u => u.FullName).ToListAsync();
        }

        public async Task<LibraryUser> GetUserAsync(int id)
        {
            return await context.LibraryUsers.AsNoTracking().FirstAsync(u => u.Id == id);
        }

        public async Task SaveUserAsync(LibraryUser user)
        {
            if (user.Id == 0)
            {
                await context.LibraryUsers.AddAsync(user);
            }
            else
            {
                var old = await context.LibraryUsers.FirstAsync(u => u.Id == user.Id);
                old.FullName = user.FullName;
                old.Email = user.Email;
                old.Phone = user.Phone;
            }
            await context.SaveChangesAsync();
        }

        //Выдача и возврат

        //Выдаёт книгу читателю, возвращает null при успехе или текст ошибки
        public async Task<string?> IssueBookAsync(int bookId, int userId)
        {
            var book = await context.Books.FirstOrDefaultAsync(b => b.Id == bookId);
            var user = await context.LibraryUsers.FirstOrDefaultAsync(u => u.Id == userId);
            if (book == null || user == null)
            {
                return "Книга или читатель не найдены.";
            }

            //Есть ли свободный экземпляр
            if (book.AvailableCopies < 1)
            {
                return "Свободных экземпляров нет, все на руках.";
            }

            // Нет ли у читателя просроченных книг
            var today = DateTime.Today;
            bool hasDebt = await context.Loans.AnyAsync(l => l.LibraryUserId == userId
                                                          && l.ReturnedAt == null
                                                          && l.DueDate < today);
            if (hasDebt)
            {
                return "У читателя есть просроченная книга, выдача невозможна.";
            }

            // Не слишком ли много книг на руках
            int count = await context.Loans.CountAsync(l => l.LibraryUserId == userId && l.ReturnedAt == null);
            if (count >= LibraryRules.MaxLoans)
            {
                return $"У читателя уже {LibraryRules.MaxLoans} книг на руках.";
            }

            // Не выдана ли эта книга ему уже
            bool alreadyHas = await context.Loans.AnyAsync(l => l.LibraryUserId == userId
                                                             && l.BookId == bookId
                                                             && l.ReturnedAt == null);
            if (alreadyHas)
            {
                return "Эта книга уже выдана данному читателю.";
            }

            // Всё хорошо: уменьшаем число свободных экземпляров и создаём выдачу
            book.AvailableCopies--;
            await context.Loans.AddAsync(new Loan
            {
                BookId = bookId,
                LibraryUserId = userId,
                IssuedAt = today,
                DueDate = today.AddDays(LibraryRules.LoanDays)
            });
            await context.SaveChangesAsync();
            return null;
        }

        // Принимает книгу обратно
        public async Task ReturnBookAsync(int loanId)
        {
            var loan = await context.Loans.Include(l => l.Book).FirstAsync(l => l.Id == loanId);
            if (loan.ReturnedAt != null)
            {
                return; //уже возвращена
            }
            loan.ReturnedAt = DateTime.Today;
            loan.Book.AvailableCopies++;
            await context.SaveChangesAsync();
        }

        public async Task<List<Loan>> GetLoansAsync(bool onlyActive)
        {
            var loans = context.Loans
                .Include(l => l.Book).ThenInclude(b => b.Author)
                .Include(l => l.LibraryUser)
                .AsNoTracking()
                .AsQueryable();

            if (onlyActive)
            {
                loans = loans.Where(l => l.ReturnedAt == null);
            }

            return await loans.OrderByDescending(l => l.IssuedAt).ThenByDescending(l => l.Id).ToListAsync();
        }

        //Задолженности

        //Не возвращённые книги, у которых срок уже прошёл
        public async Task<List<Loan>> GetDebtsAsync()
        {
            var today = DateTime.Today;
            return await context.Loans
                .Include(l => l.Book).ThenInclude(b => b.Author)
                .Include(l => l.LibraryUser)
                .AsNoTracking()
                .Where(l => l.ReturnedAt == null && l.DueDate < today)
                .OrderBy(l => l.DueDate)
                .ToListAsync();
        }
    }
}
