using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Rental_MVC_Project.Models
{
    public class AdminInsertCls
    {
        public int adminid { set; get; }
        [Required(ErrorMessage = "Enter the Name")]
        public string adminname { set; get; }
        [Required(ErrorMessage = "Enter the Phone")]
        [RegularExpression(@"^(\d{10})$", ErrorMessage = "Enter valid Phone number")]
        public string phone { set; get; }
        [EmailAddress(ErrorMessage = "Enter valid email id")]
        public string email { set; get; }
        public string pwd { set; get; }
        [Compare("pwd", ErrorMessage = "password mismatch")]
        public string confirmpwd { set; get; }
        public string adminmsg { set; get; }
    }
}