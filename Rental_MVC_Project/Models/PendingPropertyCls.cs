using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Rental_MVC_Project.Models
{
    public class PendingPropertyCls
    {
        // Common property details for admin and owner
        public int propertyid { get; set; }
        public int ownerid { get; set; }
        public string ownername { get; set; }
        public int catid { get; set; }

        public string propertyname { get; set; }
        public string description { get; set; }
        public string categoryname { get; set; }
        public string listingtype { get; set; }
        public decimal rentamount { get; set; }
        public decimal depositamount { get; set; }
        public decimal saleprice { get; set; }
        public int bedrooms { get; set; }
        public int bathrooms { get; set; }
        public decimal areasqft { get; set; }
        public string furnishing { get; set; }
        public string district { get; set; }
        public string city { get; set; }
        public string locality { get; set; }
        public string address { get; set; }
        public string pincode { get; set; }
        public string availability { get; set; }
        public List<PropertyImageCls> propertyimages { get; set; } = new List<PropertyImageCls>();//to avoid null reference error if images are empty
        public List<CheckBoxListHelper> MyFacilities { get; set; } = new List<CheckBoxListHelper>();//to avoid null error
        public DateTime posteddate { get; set; }
        public string approvalstatus { get; set; }
    }
}