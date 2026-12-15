namespace hits.blazor.electroniclibrary.gaberkornel.Data
{
    //Правила работы библиотеки
    public class LibraryRules
    {
        public const int LoanDays = 14; //Срок выдачи книги в днях
        public const int MaxLoans = 5; //Максимальное количество книг, которое может быть выдано одному читателю
        public const decimal FinePerDay = 5; //Штраф за просрочку книги в день
    }
}
