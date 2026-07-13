using LibraryManagement.DataAccess.Enums;

namespace LibraryManagement.Business.DTOs.BorrowingDTOs
{
    public class BorrowingReturnDto
    {
        public Guid Id { get; set; }
        public string BookTitle { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public DateTime BorrowedDate { get; set; } 
        public DateTime? DueDate { get; set; }
        public DateTime? ReturnedDate { get; set; }
        public decimal Fine { get; set; }
        public BorrowStatus BorrowStatus { get; set; }
        public string LibraryName { get; set; } = null!;
    }
}
