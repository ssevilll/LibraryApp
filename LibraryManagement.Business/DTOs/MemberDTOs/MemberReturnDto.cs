namespace LibraryManagement.Business.DTOs.MemberDTOs
{
    public class MemberReturnDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public decimal Loan { get; set; }
        public decimal Balance { get; set; }
        public bool IsSubscribed { get; set; }
    }
}
