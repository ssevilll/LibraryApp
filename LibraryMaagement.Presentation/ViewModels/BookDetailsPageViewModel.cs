namespace LibraryManagement.Presentation.ViewModels
{
    public class BookDetailsPageViewModel
    {
        public BookDetailsViewModel Book { get; set; } = null!;

        public List<BookDetailsViewModel> RecommendedBooks { get; set; } = new();
    }
}
