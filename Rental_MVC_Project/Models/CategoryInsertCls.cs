using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Rental_MVC_Project.Models
{
    public class CategoryInsertCls
    {
        [Required(ErrorMessage = "Enter the Category Name")]
        public string catname { set; get; }
        [Required(ErrorMessage = "Enter the Category Description")]
        public string catdesc { set; get; }
        public string catmsg { set; get; }
    }
}