using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Rental_MVC_Project.Models
{
    public class LoginCls
    {
        [Required(ErrorMessage = "Enter the email")]
        [EmailAddress(ErrorMessage = "Enter valid email id")]
        public string email { set; get; }
        [Required(ErrorMessage = "Enter the password")]
        public string pwd { set; get; }
        public string msg { set; get; }
    }
}