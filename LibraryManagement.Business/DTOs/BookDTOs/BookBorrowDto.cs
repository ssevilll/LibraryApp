using FluentValidation;
using LibraryManagement.Business.DTOs.AccountDTOs;

namespace LibraryManagement.Business.DTOs.BookDTOs
{
    public class BookBorrowDto
    {
        public string BookTitle { get; set; } = null!;
        public string UserEmail { get; set; } = null!;

    }

    public class BookBorrowDtoValidator : AbstractValidator<BookBorrowDto>
    {
        public BookBorrowDtoValidator()
        {
            RuleFor(x => x.BookTitle)
                .NotEmpty().WithMessage("Book title is required.");
            RuleFor(x => x.UserEmail)
                .NotEmpty().WithMessage("User email is required.")
                .EmailAddress().WithMessage("Invalid email format.")
                .MaximumLength(100).WithMessage("User email cannot exceed 100 characters.");
        }
    }
}   
