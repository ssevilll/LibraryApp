namespace LibraryManagement.Presentation.ViewModels
{
    public class HomeViewModel
    {
        public List<BookViewModel> MostWanted { get; set; } = new();

        public List<BookViewModel> Highlighted { get; set; } = new();
        public List<BookViewModel> Recommended { get; set; } = new();

        public string? FavoriteGenre { get; set; }
        public List<LibraryViewModel> Libraries { get; set; } = new();
    }
}
