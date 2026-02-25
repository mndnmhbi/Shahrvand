using System;
using System.ComponentModel.DataAnnotations;

namespace Shahrvand.Models
{
    [MetadataType(typeof(UserMetaData))]
    public partial class User
    {
        public class UserMetaData
        {
            public long UserID { get; set; }

            [Display(Name = "نام کاربری")]
            [Required(ErrorMessage = "انتخاب نام کاربری اجباری است")]
            public string UserName { get; set; }

            [Display(Name = "رمز عبور")]
            [DataType(DataType.Password)]
            [Required(ErrorMessage = "انتخاب رمز عبور اجباری است")]
            [StringLength(50, MinimumLength = 8,
                ErrorMessage = "رمز عبور باید حداقل ۸ کاراکتر باشد")]
            [RegularExpression(
                @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)[A-Za-z\d]+$",
                ErrorMessage = "رمز عبور باید شامل حروف بزرگ، حروف کوچک و عدد باشد و فقط از کاراکترهای انگلیسی استفاده کند"
            )]
            public string Password { get; set; }

            [Display(Name = "تکرار رمز عبور")]
            [DataType(DataType.Password)]
            [Required(ErrorMessage = "تکرار رمز عبور اجباری است")]
            [Compare("Password", ErrorMessage = "رمز عبور و تکرار آن یکسان نیستند")]
            public string ConfirmPassword { get; set; }

            [Display(Name = "ایمیل")]
            [EmailAddress(ErrorMessage = "فرمت ایمیل معتبر نیست")]
            public string Email { get; set; }

            [Display(Name = "شماره تماس")]
            public string Phone { get; set; }
        }
    }
}
