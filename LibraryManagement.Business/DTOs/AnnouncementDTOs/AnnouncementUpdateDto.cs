using FluentValidation;

namespace LibraryManagement.Business.DTOs.AnnouncementDTOs
{
    public class AnnouncementUpdateDto
    {
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public string Publisher { get; set; } = null!;
        public bool IsImportant { get; set; } = false;
    }

    public class AnnouncementUpdateDtoValidator : AbstractValidator<AnnouncementUpdateDto>
    {
        public AnnouncementUpdateDtoValidator()
        {
            RuleFor(x => x.Title).NotEmpty().WithMessage("Title is required.");
            RuleFor(x => x.Content).NotEmpty().WithMessage("Content is required.");
            RuleFor(x => x.Publisher).NotEmpty().WithMessage("Publisher is required.");
        }
    }
}
