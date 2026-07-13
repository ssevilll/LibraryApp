using FluentValidation;

namespace LibraryManagement.Business.DTOs.LibraryDTOs
{
    public class LibraryUpdateDto
    {
        public string Name { get; set; } = null!;
        public string Location { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Email { get; set; } = null!;
    }

    public class LibraryUpdateDtoValidator : AbstractValidator<LibraryUpdateDto>
    {
        public LibraryUpdateDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Location).NotEmpty();
            RuleFor(x => x.PhoneNumber).NotEmpty().Matches(@"^\+?[1-9]\d{1,14}$"); // E.164 format
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
        }
    }
}
