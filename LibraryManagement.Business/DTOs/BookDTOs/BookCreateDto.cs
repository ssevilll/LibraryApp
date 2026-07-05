using FluentValidation;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Business.DTOs.BookDTOs
{
    public class BookCreateDto
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public DateTime PublishedDate { get; set; }
        public int PageCount { get; set; }
        public decimal Rating { get; set; }
        public bool IsNew { get; set; }
        public bool InStock { get; set; }

        public Guid AuthorId { get; set; }
        public Guid LibraryId { get; set; }

        public List<Guid> GenreIds { get; set; } = new();
        public List<Guid> LanguageIds { get; set; } = new();
        public IFormFile? MainImage { get; set; }

        public List<IFormFile>? AdditionalImages { get; set; }
        //public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
    public class BookCreateDtoValidator : AbstractValidator<BookCreateDto>
    {
        public BookCreateDtoValidator()
        {
            RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Description).NotEmpty();
            RuleFor(x => x.PublishedDate).LessThanOrEqualTo(DateTime.UtcNow);
            RuleFor(x => x.MainImage).Must(file => file != null && file.Length > 0).WithMessage("Main image must not be empty.");
            RuleFor(x => x.LanguageIds).NotEmpty();
            RuleFor(x => x.PageCount).GreaterThan(0);
            RuleFor(x => x.Rating).InclusiveBetween(0, 5);
            RuleFor(x => x.AuthorId).NotEmpty();
            RuleFor(x => x.LibraryId).NotEmpty();
            RuleForEach(x => x.GenreIds).NotEmpty();
            RuleForEach(x => x.AdditionalImages).Must(file => file.Length > 0).WithMessage("Additional images must not be empty.");
        }
    }
}
