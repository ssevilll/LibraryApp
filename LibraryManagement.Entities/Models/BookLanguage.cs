namespace LibraryManagement.DataAccess.Models
{
    public class BookLanguage
    {
        public Guid BookId { get; set; }
        public Book Book { get; set; } = null!;
        public Guid LanguageId { get; set; }
        public Language Language { get; set; } = null!;
    }
}
