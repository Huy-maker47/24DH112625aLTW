using System.ComponentModel.DataAnnotations;

namespace BE.Models.ViewModel
{
    public class ChangePasswordVM
    {
        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "M?t kh?u hi?n t?i")]
        public string CurrentPassword { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "M?t kh?u m?i")]
        public string NewPassword { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "M?t kh?u nh?p l?i không kh?p.")]
        [Display(Name = "Nh?p l?i m?t kh?u m?i")]
        public string ConfirmPassword { get; set; }
    }
}