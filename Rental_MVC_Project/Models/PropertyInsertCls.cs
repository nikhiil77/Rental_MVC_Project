using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Rental_MVC_Project.Models
{
    public class ddlclass
    {
        public int catid { get; set; }
        public string catname { get; set; }
        public int did { get; set; }
        public string dname { get; set; }
        public int cid { get; set; }
        public string cname { get; set; }
        public int fid { get; set; }
        public string fname { get; set; }
        public int lid { get; set; }
        public string lname { get; set; }
    }

    public class CheckBoxListHelper//for facility cbl
    {
        public string Value { get; set; }
        public string Text { get; set; }
        public bool IsChecked { get; set; }
    }

    public class PropertyInsertCls
    {
        //Category ddl
        public int catid { get; set; }
        public List<ddlclass> categorylist { get; set; }
        //Rent/Sale ddl
        public string listingtype { get; set; }
        public List<ddlclass> listingtypelist { get; set; }
        //District ddl
        public List<ddlclass> districtlist { get; set; }//get all the district ddl values in this list
        public string district { get; set; }//store the selected district
        //city ddl
        public List<ddlclass> citylist { get; set; }//for city ddl 
        public string city { get; set; }//to store the selected city
        //Furnishing ddl
        public string furnishing { get; set; }
        public List<ddlclass> furnishinglist { get; set; }
        //Facilities cbl
        public List<CheckBoxListHelper> MyFacilities { get; set; }
        public string[] selectedFacilities { get; set; }//multiple values from facility cbl like wifi,gym,parking,etc..
        [Required(ErrorMessage = "Enter the Property Name")]
        public string propertyname { get; set; }
        [Required(ErrorMessage = "Enter the Description")]
        public string description { get; set; }
        public decimal rentamount { get; set; }
        public decimal depositamount { get; set; }
        public decimal saleprice { get; set; }
        public int bedrooms { get; set; }
        public int bathrooms { get; set; }
        public decimal areasqft { get; set; }
        public string address { get; set; }    
        public string locality { get; set; }
        public string pincode { get; set; }
        public HttpPostedFileBase[] propertyimages { get; set; }//multiple image uploads
        public string propertymsg { get; set; }
    }
}