using FluentValidation;

namespace LibraryManagement.Business.DTOs.AuthorDTOs
{
    public class AuthorCreateDto
    {
        public string Name { get; set; } = null!;
    }

    public class AuthorCreateDtoValidator : AbstractValidator<AuthorCreateDto>
    {
        public AuthorCreateDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        }
    }
}
