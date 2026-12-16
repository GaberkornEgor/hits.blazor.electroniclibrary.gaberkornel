using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace hits.blazor.electroniclibrary.gaberkornel.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        //Таблицы библиотеки
        public virtual DbSet<Author> Authors { get; set; }
        public virtual DbSet<Book> Books { get; set; }
        public virtual DbSet<LibraryUser> LibraryUsers { get; set; }
        public virtual DbSet<Loan> Loans { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            //Связи; Restict - запретить удаление, если есть связанные записи, нельзя удалить автора, если есть книги...
            builder.Entity<Book>()
                .HasOne(b => b.Author)
                .WithMany(a => a.Books)
                .HasForeignKey(b => b.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Loan>()
                .HasOne(l => l.Book)
                .WithMany(b => b.Loans)
                .HasForeignKey(l => l.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Loan>()
                .HasOne(l => l.LibraryUser)
                .WithMany(u => u.Loans)
                .HasForeignKey(l => l.LibraryUserId)
                .OnDelete(DeleteBehavior.Restrict);

            //Начальные данные
            builder.Entity<Author>().HasData(
                new Author { Id = 1, FullName = "Лев Толстой", BirthYear = 1828 },
                new Author { Id = 2, FullName = "Фёдор Достоевский", BirthYear = 1821 },
                new Author { Id = 3, FullName = "Александр Пушкин", BirthYear = 1799 },
                new Author { Id = 4, FullName = "Антон Чехов", BirthYear = 1860 },
                new Author { Id = 5, FullName = "Николай Гоголь", BirthYear = 1809 });

            //Начальные данные: книги (Total - всего экземпляров, Available - сейчас в библиотеке)
            builder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "Война и мир", AuthorId = 1, Year = 1869, Genre = "Роман-эпопея", TotalCopies = 2, AvailableCopies = 1 },
                new Book { Id = 2, Title = "Преступление и наказание", AuthorId = 2, Year = 1866, Genre = "Роман", TotalCopies = 2, AvailableCopies = 1 },
                new Book { Id = 3, Title = "Евгений Онегин", AuthorId = 3, Year = 1833, Genre = "Роман в стихах", TotalCopies = 2, AvailableCopies = 2 },
                new Book { Id = 4, Title = "Вишнёвый сад", AuthorId = 4, Year = 1904, Genre = "Пьеса", TotalCopies = 2, AvailableCopies = 2 },
                new Book { Id = 5, Title = "Мёртвые души", AuthorId = 5, Year = 1842, Genre = "Поэма", TotalCopies = 2, AvailableCopies = 2 },
                new Book { Id = 6, Title = "Анна Каренина", AuthorId = 1, Year = 1877, Genre = "Роман", TotalCopies = 2, AvailableCopies = 2 },
                new Book { Id = 7, Title = "Идиот", AuthorId = 2, Year = 1869, Genre = "Роман", TotalCopies = 2, AvailableCopies = 2 },
                new Book { Id = 8, Title = "Капитанская дочка", AuthorId = 3, Year = 1836, Genre = "Исторический роман", TotalCopies = 2, AvailableCopies = 2 });

            

            builder.Entity<LibraryUser>().HasData(
                new LibraryUser { Id = 1, FullName = "Иван Иванов Иванович", Email = "ivanov@example.com", Phone = "1234567890", RegisteredAt = new DateTime(2026, 9, 1) },
                new LibraryUser { Id = 2, FullName = "Петр Петров Петрович", Email = "petrov@example.com", Phone = "0987654321", RegisteredAt = new DateTime(2026, 9, 2) },
                new LibraryUser { Id = 3, FullName = "Сидоров Сидор Сидорович", Email = "sidorov@example.com", Phone = "1112223333", RegisteredAt = new DateTime(2026, 9, 3) });

            //Просроченные книги: у читателей 1 и 2. Читатель 3 без долгов, ему можно выдавать книги
            builder.Entity<Loan>().HasData(
                new Loan { Id = 1, BookId = 1, LibraryUserId = 1, IssuedAt = new DateTime(2026, 9, 10), DueDate = new DateTime(2026, 9, 20) },
                new Loan { Id = 2, BookId = 2, LibraryUserId = 2, IssuedAt = new DateTime(2026, 9, 11), DueDate = new DateTime(2026, 9, 21) });
        }
    }
}
