using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Rental_MVC_Project.Models
{
    public class FacilityInsertCls
    {
        [Required(ErrorMessage = "Enter the Facility Name")]
        public string facilityname { set; get; }
        public string facilitymsg { set; get; }
    }
}