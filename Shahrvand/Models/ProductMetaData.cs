using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Shahrvand.Models
{
    [MetadataType(typeof(ProductMetaData))]
    public partial class Prodoct
    {
        public class ProductMetaData
        {

            public int ID { get; set; }

            [Required(ErrorMessage ="انتخاب دسته بندی محصول اجباری است.")]
            public int CategoryID { get; set; }

            [Required(ErrorMessage = "درج نام محصول اجباری است.")]
            public string Name { get; set; }

            public string Producer { get; set; }
            //[Required(ErrorMessage = "درج توضیحات محصول اجباری است.")]

            public string Description { get; set; }

            public string ImageURL { get; set; }

            [Required(ErrorMessage = "درج قیمت محصول اجباری است.")]
            public int OrginalPrice { get; set; }

            public int DiscountPrice { get; set; }
            [Required(ErrorMessage = "درج موجودی محصول اجباری است.")]

            public bool IsAvailable { get; set; }

            public int LikeCount { get; set; }

        }
    }
   
}