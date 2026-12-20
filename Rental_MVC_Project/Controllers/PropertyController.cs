using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Rental_MVC_Project.Models;

namespace Rental_MVC_Project.Controllers
{
    public class PropertyController : Controller
    {
        MVC_Project_DBEntities dbobj = new MVC_Project_DBEntities();
        PropertyDB DBclsobj = new PropertyDB();
        // GET: Property
        public ActionResult Insertproperty_Pageload()
        {
            PropertyInsertCls clsobj = new PropertyInsertCls();

            // Category ddl
            List<ddlclass> catList = DBclsobj.SelectCategories();
            ViewBag.SelectCategory = new SelectList(catList, "catid", "catname");

            // Facilities cbl
            clsobj.MyFacilities = DBclsobj.SelectFacilities();

            // Listing Type DDL
            List<ddlclass> listingList = new List<ddlclass>()
            {
                new ddlclass { lid = 1, lname = "Rent" },
                new ddlclass { lid = 2, lname = "Sale" }
            };
            ViewBag.SelectListingType = new SelectList(listingList, "lid", "lname");

            // District DDL
            List<ddlclass> dList = DBclsobj.SelectDistricts();
            ViewBag.SelectDistrict = new SelectList(dList, "did", "dname");

            // Furnishing DDL
            List<ddlclass> fList = new List<ddlclass>()
            {
                new ddlclass { fid = 1, fname = "Fully Furnished" },
                new ddlclass { fid = 2, fname = "Semi Furnished" },
                new ddlclass { fid = 3, fname = "Unfurnished" }
            };
            ViewBag.SelectFurnishing = new SelectList(fList, "fid", "fname");
            return View(clsobj);
        }
        public JsonResult GetCities(int did)//get cities as json data
        {
            var cities = GetCitiesByDistrictId(did);
            return Json(cities, JsonRequestBehavior.AllowGet);
        }
        private List<SelectListItem> GetCitiesByDistrictId(int did)
        {
            var getcities = DBclsobj.SelectCities(did);//stores the cities as list in getcities variable retieved using district id
            var citiesbydistrict = getcities.Select(a => new SelectListItem()
            {
                Value = a.cname,
                Text = a.cname
            }).ToList();
            return citiesbydistrict;
        }
        public ActionResult Insertproperty_BtnClick(PropertyInsertCls clsobj,HttpPostedFileBase[] file,FormCollection form)
        {
            if (ModelState.IsValid)
            {
                // Get logged-in Owner ID
                int ownerid = Convert.ToInt32(Session["uid"]);
                // Get Category ID
                clsobj.catid = Convert.ToInt32(form["ddlcategory"]);
                // Get Listing Type
                int lid = Convert.ToInt32(form["ddllistingtype"]);
                List<ddlclass> listingList = new List<ddlclass>()
                {
                    new ddlclass { lid = 1, lname = "Rent" },
                    new ddlclass { lid = 2, lname = "Sale" }
                };
                clsobj.listingtype = listingList.FirstOrDefault(a => a.lid == lid).lname;
                // Get District Name
                int did = Convert.ToInt32(form["ddldistrict"]);
                List<ddlclass> dList = DBclsobj.SelectDistricts();
                clsobj.district = dList.FirstOrDefault(a => a.did == did).dname;
                // Get City Name
                clsobj.city = form["ddlcity"];
                // Get Furnishing
                int fid = Convert.ToInt32(form["ddlfurnishing"]);
                List<ddlclass> fList = new List<ddlclass>()
                {
                    new ddlclass { fid = 1, fname = "Fully Furnished" },
                    new ddlclass { fid = 2, fname = "Semi Furnished" },
                    new ddlclass { fid = 3, fname = "Unfurnished" }
                };
                clsobj.furnishing = fList.FirstOrDefault(a => a.fid == fid).fname;
                dbobj.sp_propertyInsert(ownerid,clsobj.catid,clsobj.propertyname,clsobj.description,clsobj.listingtype,clsobj.rentamount,clsobj.depositamount,clsobj.saleprice,clsobj.bedrooms,
                                        clsobj.bathrooms,clsobj.areasqft,clsobj.furnishing,clsobj.address,clsobj.district,clsobj.city,clsobj.locality,clsobj.pincode,DateTime.Today);
                //get Property id to insert into property images table
                int propertyid = Convert.ToInt32(dbobj.sp_getPropertyId(ownerid).FirstOrDefault());
                //  Upload Multiple Images
                if (file != null)
                {
                    foreach (var img in file)
                    {
                        if (img != null && img.ContentLength > 0)
                        {
                            string fname = Path.GetFileName(img.FileName);
                            var s = Server.MapPath("~/PropertyImages");
                            string pa = Path.Combine(s, fname);
                            img.SaveAs(pa);var fullpath = Path.Combine("~/PropertyImages", fname);
                            dbobj.sp_propertyImageInsert(propertyid, fullpath);
                        }
                    }
                }
                //Insert into  Facilities table
                var selectedFacilities = form.GetValues("selectedFacilities");
                if (selectedFacilities != null)
                {
                    foreach (var facility in selectedFacilities)
                    {
                        int facilityid = Convert.ToInt32(facility);
                        dbobj.sp_propertyFacilityInsert(propertyid, facilityid);
                    }
                }
                ModelState.Clear();//clear the previous state after insertion..
                PropertyInsertCls newobj = new PropertyInsertCls();//empty object for fresh form after inserting
                newobj.propertymsg = "Property inserted successfully";
                BindPropertyLists(newobj);
                return View("Insertproperty_Pageload", newobj);
            }
            else
            {
                BindPropertyLists(clsobj);
            }
            return View("Insertproperty_Pageload", clsobj);
        }
        private void BindPropertyLists(PropertyInsertCls obj)//re-bind after model state bcome invalid
        {
            List<ddlclass> catList = DBclsobj.SelectCategories();//Category
            ViewBag.SelectCategory = new SelectList(catList, "catid", "catname");          
            obj.MyFacilities = DBclsobj.SelectFacilities();//Facilities
            List<ddlclass> listingList = new List<ddlclass>()
            {
                new ddlclass { lid = 1, lname = "Rent" },
                new ddlclass { lid = 2, lname = "Sale" }
            };
            ViewBag.SelectListingType = new SelectList(listingList, "lid", "lname");//Listing Type          
            List<ddlclass> dList = DBclsobj.SelectDistricts();
            ViewBag.SelectDistrict = new SelectList(dList, "did", "dname");//District
            List<ddlclass> fList = new List<ddlclass>()
            {
                new ddlclass { fid = 1, fname = "Fully Furnished" },
                new ddlclass { fid = 2, fname = "Semi Furnished" },
                new ddlclass { fid = 3, fname = "Unfurnished" }
            };
            ViewBag.SelectFurnishing = new SelectList(fList, "fid", "fname");//Furnishing
        }
    }
}