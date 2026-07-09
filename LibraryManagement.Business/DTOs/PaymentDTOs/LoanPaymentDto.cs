namespace LibraryManagement.Business.DTOs.PaymentDTOs
{
    public class LoanPaymentDto
    {
        public decimal Amount { get; set; }

        public string CardNumber { get; set; } = null!;

        public string Expiry { get; set; } = null!;

        public string CVC { get; set; } = null!;
    }
}
