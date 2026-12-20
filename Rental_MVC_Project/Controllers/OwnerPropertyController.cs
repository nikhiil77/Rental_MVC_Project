using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Rental_MVC_Project.Models;

namespace Rental_MVC_Project.Controllers
{
    public class OwnerPropertyController : Controller
    {
        MVC_Project_DBEntities dbobj = new MVC_Project_DBEntities();//to access the db objects
        GetPropertyDB DBclsobj = new GetPropertyDB();//to access the property 
        PropertyDB propDBobj = new PropertyDB();//to access the ddl and cbl
        // GET: OwnerProperty

        public ActionResult MyProperties_Pageload()
        {
            int ownerid = Convert.ToInt32(Session["uid"]);//retrieve the logged in owner id from session
            List<PendingPropertyCls> ownerlist = DBclsobj.GetOwnerProperties(ownerid);
            return View(ownerlist);
        }
        public ActionResult PropertyDetails(int id)
        {
            int ownerid = Convert.ToInt32(Session["uid"]);
            PendingPropertyCls ob = DBclsobj.GetPropertyDetails(id);
            if (ob == null || ob.propertyid == 0 || ob.ownerid != ownerid)
            {
                return HttpNotFound();
            }
            ob.MyFacilities = DBclsobj.GetPropertyFacilities(id);
            ob.propertyimages = DBclsobj.GetPropertyImages(id);
            return View(ob);
        }
        public ActionResult EditProperty(int id)//to load the existing values of the property which we are going to edit
        {
            int ownerid = Convert.ToInt32(Session["uid"]);
            PendingPropertyCls ob = DBclsobj.GetPropertyDetails(id);

            if (ob == null || ob.propertyid == 0 || ob.ownerid != ownerid)
            {
                return HttpNotFound();
            }
            var catlist = propDBobj.SelectCategories();
            ViewBag.CategoryList = catlist;
            var districtlist = propDBobj.SelectDistricts();
            
            var selecteddistrict = districtlist.FirstOrDefault(a => a.dname == ob.district);

            ViewBag.DistrictList = districtlist;
            var citylist = propDBobj.SelectCities(selecteddistrict.did);

            ViewBag.CityList = citylist;
            var allfacilities = propDBobj.SelectFacilities();
            var selectedfacilities = DBclsobj.GetPropertyFacilities(id);
            foreach (var item in allfacilities)
            {
                if (selectedfacilities.Any(a => a.Value == item.Value))
                {
                    item.IsChecked = true;
                }
            }
            ob.MyFacilities = allfacilities;
            ob.propertyimages = DBclsobj.GetPropertyImages(id);
            List<ddlclass> listingList = new List<ddlclass>()
            {
                new ddlclass { lid = 1, lname = "Rent" },
                new ddlclass { lid = 2, lname = "Sale" }
            };
            ViewBag.SelectListingType = new SelectList(listingList, "lid", "lname",ob.listingtype == "Rent" ? 1 : 2);
            List<ddlclass> fList = new List<ddlclass>()
            {
                new ddlclass { fid = 1, fname = "Fully Furnished" },
                new ddlclass { fid = 2, fname = "Semi Furnished" },
                new ddlclass { fid = 3, fname = "Unfurnished" }
            };
            int fid = fList.FirstOrDefault(a => a.fname == ob.furnishing).fid;
            ViewBag.SelectFurnishing = new SelectList(fList, "fid", "fname", fid);
           
            return View(ob);
        }
        public ActionResult UpdateProperty_BtnClick(PendingPropertyCls ob, HttpPostedFileBase[] file, FormCollection form)
        {
            int ownerid = Convert.ToInt32(Session["uid"]);
            //Verify property belongs to this owner
            PendingPropertyCls existing = DBclsobj.GetPropertyDetails(ob.propertyid);
            if (existing == null || existing.propertyid == 0 || existing.ownerid != ownerid)
            {
                return HttpNotFound();
            }
            ob.catid = Convert.ToInt32(form["catid"]);//get category id
            int lid = Convert.ToInt32(form["ddllistingtype"]);//get the listing type ddl
            List<ddlclass> listingList = new List<ddlclass>()
            {
                new ddlclass { lid = 1, lname = "Rent" },
                new ddlclass { lid = 2, lname = "Sale" }
            };
            ob.listingtype = listingList.FirstOrDefault(a => a.lid == lid).lname;
            int fid = Convert.ToInt32(form["ddlfurnishing"]);
            List<ddlclass> fList = new List<ddlclass>()
            {
                new ddlclass { fid = 1, fname = "Fully Furnished" },
                new ddlclass { fid = 2, fname = "Semi Furnished" },
                new ddlclass { fid = 3, fname = "Unfurnished" }
            };
            ob.furnishing = fList.FirstOrDefault(a => a.fid == fid).fname;
            int did = Convert.ToInt32(form["District"]);
            List<ddlclass> districtlist = propDBobj.SelectDistricts();
            ob.district = districtlist.FirstOrDefault(a => a.did == did).dname;
            ob.city = form["City"];
            //Update Property Details
            dbobj.sp_updateProperty(ob.propertyid,ownerid,ob.catid,ob.propertyname,ob.description,ob.listingtype,ob.rentamount,
                                    ob.depositamount,ob.saleprice,ob.bedrooms,ob.bathrooms,ob.areasqft,ob.furnishing,ob.address,
                                    ob.district,ob.city,ob.locality,ob.pincode,ob.availability);
            //delete unwanted facilities from the property
            dbobj.sp_deletePropertyFacilities(ob.propertyid);
            //Insert newly selected facilities
            var selectedFacilities = form.GetValues("selectedFacilities");
            if (selectedFacilities != null)
            {
                foreach (var facility in selectedFacilities)
                {
                    int facilityid = Convert.ToInt32(facility);
                    dbobj.sp_propertyFacilityInsert(ob.propertyid, facilityid);
                }
            }
            //Delete selected existing images
            var oldimages = DBclsobj.GetPropertyImages(ob.propertyid);
            string deleteImages = form["deleteImageIds"];//get the selected image ids to delete
            if (!string.IsNullOrEmpty(deleteImages))
            {
                string[] imageIds = deleteImages.Split(',');//example of iamgeIDs be like 1,3,4
                foreach (var id in imageIds)
                {
                    int imageid = Convert.ToInt32(id);
                    var selectedImage = oldimages.FirstOrDefault(a => a.imageid == imageid);
                    if (selectedImage != null)
                    {
                        string imagepath = selectedImage.imagepath.Replace("~/", "").Replace("\\", "/");
                        string serverpath = Server.MapPath("~/" + imagepath);
                        if (System.IO.File.Exists(serverpath))
                        {
                            System.IO.File.Delete(serverpath);
                        }
                        dbobj.sp_deletePropertyImage(imageid, ob.propertyid);
                    }
                }
            }
            //Add new images
            if (file != null)
            {
                foreach (var img in file)
                {
                    if (img != null && img.ContentLength > 0)
                    {
                        string fname = Path.GetFileName(img.FileName);
                        string newname = Guid.NewGuid().ToString() + fname;
                        var s = Server.MapPath("~/PropertyImages");
                        string pa = Path.Combine(s, newname);
                        img.SaveAs(pa);
                        var fullpath = Path.Combine("~/PropertyImages", newname);
                        dbobj.sp_propertyImageInsert(ob.propertyid, fullpath);
                    }
                }
            }
            return RedirectToAction("MyProperties_Pageload");
        }
        public ActionResult ResubmitProperty(int id)
        {
            int ownerid = Convert.ToInt32(Session["uid"]);
            PendingPropertyCls ob = DBclsobj.GetPropertyDetails(id);
            //Verify property belongs to this owner
            if (ob == null || ob.propertyid == 0 || ob.ownerid != ownerid)
            {
                return HttpNotFound();
            }
            dbobj.sp_resubmitProperty(id, ownerid);
            return RedirectToAction("MyProperties_Pageload");
        }
        public ActionResult UpdateAvailability(int id)
        {
            int ownerid = Convert.ToInt32(Session["uid"]);
            var property = dbobj.Properties.Where(x => x.PropertyId == id && x.OwnerId == ownerid).FirstOrDefault();
            if (property == null)
            {
                return HttpNotFound();
            }
            if (property.Availability == "Available")
            {
                if (property.ListingType == "Rent")
                {
                    property.Availability = "Rented";
                }
                else if (property.ListingType == "Sale")
                {
                    property.Availability = "Sold";
                }
            }
            else
            {
                property.Availability = "Available";
            }
            dbobj.SaveChanges();
            return RedirectToAction("MyProperties_Pageload");
        }
    }
}