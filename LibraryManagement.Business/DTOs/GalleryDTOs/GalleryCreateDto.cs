using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace LibraryManagement.Business.DTOs.GalleryDTOs
{
    public class GalleryCreateDto
    {
        public IFormFile Photo { get; set; } = null!;
    }

    public class GalleryCreateDtoValidator : AbstractValidator<GalleryCreateDto>
    {
        public GalleryCreateDtoValidator()
        {
            RuleFor(x => x.Photo)
                .NotNull().WithMessage("Photo is required.")
                .Must(file => file.Length > 0).WithMessage("Photo cannot be empty.")
                .Must(file => file.ContentType.StartsWith("image/")).WithMessage("Only image files are allowed.");
        }
    }
}
