using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Presentation.ViewModels
{
    public class ResetPasswordViewModel
    {
        public string Email { get; set; } = null!;

        public string Token { get; set; } = null!;

        [Required]
        [MinLength(6)]
        public string NewPassword { get; set; } = null!;

        [Required]
        [Compare(nameof(NewPassword))]
        public string ConfirmPassword { get; set; } = null!;
    }
}
