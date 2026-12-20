using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;

namespace Rental_MVC_Project.Models
{
    public class PropertyDB
    {
        MVC_Project_DBEntities dbobj = new MVC_Project_DBEntities();     
        public List<ddlclass> SelectCategories()
        {
            var getdata = new List<ddlclass>();
            getdata = dbobj.sp_getCategory().Select(c => new ddlclass
            {
                catid = c.CatId,
                catname = c.CatName
            }).ToList();//LINQ method to retreive from DB
            return getdata;
        }
        public List<CheckBoxListHelper> SelectFacilities()
        {
            var getdata = new List<CheckBoxListHelper>();
            getdata = dbobj.sp_getFacilities()
                .Select(f => new CheckBoxListHelper
                {
                    Value = f.FacilityId.ToString(),
                    Text = f.FacilityName,
                    IsChecked = false
                }).ToList();
            return getdata;
        }
        public List<ddlclass> SelectDistricts()
        {
            List<ddlclass> districtList = new List<ddlclass>()
            {
                new ddlclass { did = 1, dname = "Ernakulam" },
                new ddlclass { did = 2, dname = "Thiruvananthapuram" },
                new ddlclass { did = 3, dname = "Kozhikode" },
                new ddlclass { did = 4, dname = "Thrissur" },
                new ddlclass { did = 5, dname = "Kottayam" }
            };
            return districtList;
        }
        public List<ddlclass> SelectCities(int did)
        {
            List<ddlclass> cityList = new List<ddlclass>();
            switch (did)
            {
                // Ernakulam
                case 1:
                    cityList.Add(new ddlclass { cid = 1, cname = "Kochi" });
                    cityList.Add(new ddlclass { cid = 2, cname = "Aluva" });
                    cityList.Add(new ddlclass { cid = 3, cname = "Kalamassery" });
                    break;
                // Thiruvananthapuram
                case 2:
                    cityList.Add(new ddlclass { cid = 4, cname = "Thiruvananthapuram" });
                    cityList.Add(new ddlclass { cid = 5, cname = "Neyyattinkara" });
                    cityList.Add(new ddlclass { cid = 6, cname = "Attingal" });
                    break;
                // Kozhikode
                case 3:
                    cityList.Add(new ddlclass { cid = 7, cname = "Kozhikode" });
                    cityList.Add(new ddlclass { cid = 8, cname = "Vadakara" });
                    cityList.Add(new ddlclass { cid = 9, cname = "Koyilandy" });
                    break;
                // Thrissur
                case 4:
                    cityList.Add(new ddlclass { cid = 10, cname = "Thrissur" });
                    cityList.Add(new ddlclass { cid = 11, cname = "Chalakudy" });
                    cityList.Add(new ddlclass { cid = 12, cname = "Guruvayur" });
                    break;
                // Kottayam
                case 5:
                    cityList.Add(new ddlclass { cid = 13, cname = "Kottayam" });
                    cityList.Add(new ddlclass { cid = 14, cname = "Changanassery" });
                    cityList.Add(new ddlclass { cid = 15, cname = "Pala" });
                    break;
            }
            return cityList;
        }
        
    }
}