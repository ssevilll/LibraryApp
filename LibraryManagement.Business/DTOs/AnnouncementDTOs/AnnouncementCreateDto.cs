using FluentValidation;

namespace LibraryManagement.Business.DTOs.AnnouncementDTOs
{
    public class AnnouncementCreateDto
    {
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public string Publisher { get; set; } = null!;
        public bool IsImportant { get; set; } = false;
    }

    public class AnnouncementCreateDtoValidator : AbstractValidator<AnnouncementCreateDto>
    {
        public AnnouncementCreateDtoValidator()
        {
            RuleFor(x => x.Title).NotEmpty().WithMessage("Title is required.");
            RuleFor(x => x.Content).NotEmpty().WithMessage("Content is required.");
            RuleFor(x => x.Publisher).NotEmpty().WithMessage("Publisher is required.");
        }
    }
}
