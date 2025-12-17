using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EasyShop.Models
{
	public class ContactEnquiry
	{
        public int EnqID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public DateTime Created_dt { get; set; }
    }
}