using LibraryManagement.DataAccess.Enums;

namespace LibraryManagement.Business.DTOs.BorrowingDTOs
{
    public class BorrowingUpdateDto
    {
        public DateTime? ReturnedDate { get; set; }

        public BorrowStatus BookStatus { get; set; }
    }
}
