using FluentValidation;

namespace LibraryManagement.Business.DTOs.ProfileDTOs
{
    public class UpdateProfileDto
    {
        public string FullName { get; set; }
    }

    public class UpdateProfileDtoValidator : AbstractValidator<UpdateProfileDto>
    {
        public UpdateProfileDtoValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty()
                .MaximumLength(100);
        }
    }
}
