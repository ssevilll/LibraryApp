namespace LibraryManagement.Business.DTOs.PaymentDTOs
{
    public class PayLoanDto
    {
        public decimal Amount { get; set; }

        public string CardNumber { get; set; } = null!;

        public int ExpiryMonth { get; set; }

        public int ExpiryYear { get; set; }

        public string Cvc { get; set; } = null!;
    }
}
