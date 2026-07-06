using FluentValidation;

namespace LibraryManagement.Business.DTOs.StudyRoomDTOs
{
    public class StudyRoomUpdateDto
    {
        public string Name { get; set; } = null!;
        public int Capacity { get; set; }
        public bool IsAvailable { get; set; }
        public Guid LibraryId { get; set; }

        public List<Guid> AmenityIds { get; set; } = new();
    }

    public class StudyRoomUpdateDtoValidator : AbstractValidator<StudyRoomUpdateDto>
    {
        public StudyRoomUpdateDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Name cannot exceed 100 characters.");
            RuleFor(x => x.Capacity)
                .GreaterThan(0).WithMessage("Capacity must be greater than 0.");
            RuleFor(x => x.LibraryId)
                .NotEmpty().WithMessage("LibraryId is required and must be valid.");
        }
    }
}