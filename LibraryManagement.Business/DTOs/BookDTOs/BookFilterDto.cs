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
        public List<string>? GenreNames { get; set; }
    }

    public class BookFilterDtoValidator : AbstractValidator<BookFilterDto>
    {
        public BookFilterDtoValidator()
        {
            RuleFor(x => x.MinPages)
                .GreaterThanOrEqualTo(0)
                .When(x => x.MinPages.HasValue)
                .WithMessage("MinPages must be greater than or equal to 0.");
            RuleFor(x => x.MaxPages)
                .GreaterThanOrEqualTo(0)
                .When(x => x.MaxPages.HasValue)
                .WithMessage("MaxPages must be greater than or equal to 0.");
            RuleFor(x => x.FromYear)
                .GreaterThanOrEqualTo(0)
                .When(x => x.FromYear.HasValue)
                .WithMessage("FromYear must be greater than or equal to 0.");
            RuleFor(x => x.ToYear)
                .GreaterThanOrEqualTo(0)
                .When(x => x.ToYear.HasValue)
                .WithMessage("ToYear must be greater than or equal to 0.");
            RuleFor(x => x.MinRating)
                .InclusiveBetween(0, 5)
                .When(x => x.MinRating.HasValue)
                .WithMessage("MinRating must be between 0 and 5.");
        }
    }
}
