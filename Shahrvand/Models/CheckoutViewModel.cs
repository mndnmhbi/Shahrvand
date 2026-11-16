using System.ComponentModel.DataAnnotations;

namespace Shahrvand.Models.ViewModels
{
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "نام و نام خانوادگی اجباری است")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "شماره تماس اجباری است")]
        [RegularExpression(@"^09\d{9}$",
            ErrorMessage = "شماره موبایل معتبر نیست")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "آدرس اجباری است")]
        public string Address { get; set; }

        public string PaymentMethod { get; set; }

        public string BankName { get; set; }

        public string Description { get; set; }
    }
}