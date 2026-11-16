using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Shahrvand.Models.ViewModels
{
    public class UserProfileViewModel
    {
        public long UserID { get; set; }

        public string Fullname { get; set; }

        public string UserName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public string Profileimg { get; set; }

        public DateTime? RegisterDate { get; set; }

        public string RoleName { get; set; }

        public int OrderCount { get; set; }

        public int FavoriteCount { get; set; }
    }
}