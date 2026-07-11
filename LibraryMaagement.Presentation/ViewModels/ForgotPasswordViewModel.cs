using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Presentation.ViewModels
{
    public class ForgotPasswordViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;
    }
}
