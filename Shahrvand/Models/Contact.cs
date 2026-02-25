using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Shahrvand.Models
{
    public class Contact
    {
        [Required(ErrorMessage ="عنوان پیام را انتخاب کنید")]
        public string subject { get; set; }

        [Required(ErrorMessage = "نام خود را وارد کنید")]
        public string name { get; set; }



        [Required(ErrorMessage ="پیام خود را وارد کنید")]
        public string message { get; set; }
        public string email { get; set; }
        public bool send_reply { get; set; }
        [Required]
        public string satisfaction { get; set; }

    }
}