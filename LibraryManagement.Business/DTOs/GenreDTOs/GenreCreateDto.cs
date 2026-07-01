using FluentValidation;

namespace LibraryManagement.Business.DTOs.GenreDTOs
{
    public class GenreCreateDto
    {
        public string Name { get; set; } = null!;
    }

    public class GenreCreateDtoValidator : AbstractValidator<GenreCreateDto>
    {
        public GenreCreateDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        }
    }
}