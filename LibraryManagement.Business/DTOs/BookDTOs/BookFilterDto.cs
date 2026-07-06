using FluentValidation;

namespace LibraryManagement.Business.DTOs.BookDTOs
{
    public class BookFilterDto
    {
        public string? Search { get; set; }        

        public Guid? AuthorId { get; set; }

        public List<Guid>? GenreIds { get; set; }

        public Guid? LanguageId { get; set; }

        public int? MinPages { get; set; }

        public int? MaxPages { get; set; }

        public int? FromYear { get; set; }

        public int? ToYear { get; set; }

        public double? MinRating { get; set; } = 0;

        public bool? AvailableNow { get; set; } = false;
    }


}
