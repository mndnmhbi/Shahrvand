using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Shahrvand.Models.ViewModels
{
    public class ProductCategoryViewModel
    {
        public int ProductID { get; set; }

        public string ProductName { get; set; }

        public string ImageURL { get; set; }

        public int CategoryID { get; set; }

        public string CategoryName { get; set; }
    }
}