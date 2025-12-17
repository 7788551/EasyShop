using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EasyShop.Models
{
	public class Products
	{
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string ProductDescription { get; set; }
        public decimal ActualPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public string Stock { get; set; }
        public HttpPostedFileBase CoverImg { get; set; }
        public string CoverImgName { get; set; }
        public HttpPostedFileBase SecongImg { get; set; }
        public string SecongImgName { get; set; }
        public HttpPostedFileBase ThirdImg { get; set; }
        public string ThirdImgName { get; set; }
        public HttpPostedFileBase FourthImg { get; set; }
        public string FourthImgName { get; set; }
        public DateTime Created_dt { get; set; }    
    }
}