using FluentValidation;

namespace LibraryManagement.Business.DTOs.AnnouncementDTOs
{
    public class AnnouncementUpdateDto
    {
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public DateTime AnnounceDate { get; set; }
        public string Publisher { get; set; } = null!;
        public bool IsImportant { get; set; } = false;
    }

    public class AnnouncementUpdateDtoValidator : AbstractValidator<AnnouncementUpdateDto>
    {
        public AnnouncementUpdateDtoValidator()
        {
            RuleFor(x => x.Title).NotEmpty().WithMessage("Title is required.");
            RuleFor(x => x.Content).NotEmpty().WithMessage("Content is required.");
            RuleFor(x => x.AnnounceDate).NotEmpty().WithMessage("AnnounceDate is required.")
                .Must(date => date > DateTime.Now).WithMessage("AnnounceDate can not be in the past.");
            RuleFor(x => x.Publisher).NotEmpty().WithMessage("Publisher is required.");
        }
    }
}
