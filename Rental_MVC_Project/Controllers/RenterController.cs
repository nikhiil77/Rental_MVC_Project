using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Rental_MVC_Project.Models;

namespace Rental_MVC_Project.Controllers
{
    public class RenterController : Controller
    {
        MVC_Project_DBEntities dbobj = new MVC_Project_DBEntities();
        RenterPropertyDB DBclsobj = new RenterPropertyDB();
        PropertyRequestDB requestDB = new PropertyRequestDB();

        // GET: Renter
        public ActionResult RenterHome_Pageload()
        {
            List<PendingPropertyCls> propertylist = DBclsobj.GetApprovedProperties();
            ViewBag.CategoryList = DBclsobj.GetCategory();
            return View(propertylist);
        }
        public ActionResult searchproperty_click(string propertyname, string listingtype, string category, string facilities, string city, string district)
        {
            string qry = "";
            if (!string.IsNullOrWhiteSpace(propertyname))
                qry += " AND p.PropertyName LIKE '%" + propertyname + "%'";
            if (!string.IsNullOrWhiteSpace(listingtype))
                qry += " AND p.ListingType = '" + listingtype + "'";
            if (!string.IsNullOrWhiteSpace(category))
                qry += " AND p.CatId = " + category;
            if (!string.IsNullOrWhiteSpace(city))
                qry += " AND p.City LIKE '%" + city + "%'";
            if (!string.IsNullOrWhiteSpace(district))
                qry += " AND p.District LIKE '%" + district + "%'";
            if (!string.IsNullOrWhiteSpace(facilities))
                qry += " AND p.PropertyId IN (SELECT pf.PropertyId FROM PropertyFacilities pf INNER JOIN Facilities f ON pf.FacilityId = f.FacilityId WHERE f.FacilityName LIKE '%" + facilities + "%')";

            List<PendingPropertyCls> propertylist = DBclsobj.SearchApprovedProperties(qry);
            // Restore search values
            ViewBag.PropertyName = propertyname;
            ViewBag.ListingType = listingtype;
            ViewBag.Category = category;
            ViewBag.Facilities = facilities;
            ViewBag.City = city;
            ViewBag.District = district;

            ViewBag.CategoryList = DBclsobj.GetCategory();
            return View("RenterHome_Pageload", propertylist);
        }
        public ActionResult PropertyDetails_Display(int id)
        {
            PendingPropertyCls ob = DBclsobj.GetApprovedPropertyDetails(id);
            if (ob == null || ob.propertyid == 0)
            {
                return HttpNotFound();
            }
            ob.MyFacilities = DBclsobj.GetPropertyFacilities(id);
            return View(ob);
        }
        public ActionResult PropertyRequestForm_Pageload(int id)
        {
            var property = dbobj.Properties.Where(x => x.PropertyId == id && x.ApprovalStatus == "Approved").FirstOrDefault();
            if (property == null)
            {
                return HttpNotFound();
            }
            if (property.Availability != "Available")
            {
                if (property.Availability == "Rented")
                {
                    TempData["UnavailableMessage"] ="This property has already been rented. Please try other available properties.";
                }
                else if (property.Availability == "Sold")
                {
                    TempData["UnavailableMessage"] ="This property has already been sold. Please try other available properties.";
                }
                return RedirectToAction("PropertyDetails_Display", new { id = id });
            }
            ViewBag.PropertyId = id;
            ViewBag.ListingType = property.ListingType;
            return View();
        }
        public ActionResult SendPropertyRequest_Click(PropertyRequestCls ob)
        {
            var property = dbobj.Properties.Where(x => x.PropertyId == ob.propertyid &&x.ApprovalStatus == "Approved").FirstOrDefault();
            if (property == null)
            {
                return HttpNotFound();
            }
            if (property.Availability != "Available")
            {
                if (property.Availability == "Rented")
                {
                    TempData["UnavailableMessage"] ="Sorry! This property has already been rented. Please try other available properties.";
                }
                else if (property.Availability == "Sold")
                {
                    TempData["UnavailableMessage"] ="Sorry! This property has already been sold. Please try other available properties.";
                }
                return RedirectToAction("PropertyDetails_Display",new { id = ob.propertyid });
            }
            ob.renterid = Convert.ToInt32(Session["uid"]);
            requestDB.InsertPropertyRequest(ob);
            return RedirectToAction("MyPropertyRequests_Pageload");
        }
        public ActionResult MyPropertyRequests_Pageload()
        {
            int renterid = Convert.ToInt32(Session["uid"]);
            List<PropertyRequestCls> requestlist = requestDB.GetRenterRequests(renterid);
            return View(requestlist);
        }
        public ActionResult DeletePropertyRequest_Click(int id)
        {
            int renterid = Convert.ToInt32(Session["uid"]);
            //LinQ method to delete instead of using ADO.NET
            var request = dbobj.PropertyRequests.Where(x => x.RequestId == id && x.RenterId == renterid &&(x.Status == "Pending" || x.Status == "Rejected")).FirstOrDefault();
            if (request != null)
            {
                dbobj.PropertyRequests.Remove(request);
                dbobj.SaveChanges();
            }
            return RedirectToAction("MyPropertyRequests_Pageload");
        }
        public ActionResult EditPropertyRequest_Pageload(int id)
        {
            int renterid = Convert.ToInt32(Session["uid"]);
            var request = dbobj.PropertyRequests.Where(x => x.RequestId == id &&x.RenterId == renterid &&(x.Status == "Pending" || x.Status == "Rejected")).FirstOrDefault();
            if (request == null)
            {
                return HttpNotFound();
            }
            PropertyRequestCls ob = new PropertyRequestCls();
            ob.requestid = request.RequestId;
            ob.propertyid = request.PropertyId;
            ob.message = request.Message;
            ob.checkindate = request.CheckInDate;
            ob.checkoutdate = request.CheckOutDate;
            var property = dbobj.Properties.Where(x => x.PropertyId == request.PropertyId).FirstOrDefault();
            if (property.Availability != "Available")
            {
                TempData["UnavailableMessage"] ="This property is no longer available. You cannot update this request.";
                return RedirectToAction("PropertyDetails_Display",new { id = property.PropertyId });
            }
            ViewBag.ListingType = property.ListingType;
            return View(ob);
        }
        public ActionResult EditPropertyRequest_Click(PropertyRequestCls ob)
        {
            int renterid = Convert.ToInt32(Session["uid"]);
            var request = dbobj.PropertyRequests.Where(x => x.RequestId == ob.requestid &&x.RenterId == renterid && (x.Status == "Pending" || x.Status == "Rejected")).FirstOrDefault();
            if (request != null)
            {
                var property = dbobj.Properties.Where(x => x.PropertyId == request.PropertyId).FirstOrDefault();
                request.Message = ob.message;
                if (property.ListingType == "Rent")
                {
                    request.CheckInDate = ob.checkindate;
                    request.CheckOutDate = ob.checkoutdate;
                }
                else
                {
                    request.CheckInDate = null;
                    request.CheckOutDate = null;
                }
                if (request.Status == "Rejected")
                {
                    request.Status = "Pending";
                    request.RequestDate = DateTime.Now;
                    request.OwnerResponse = null;
                    request.VisitDate = null;
                    request.VisitTime = null;
                }
                dbobj.SaveChanges();
            }
            return RedirectToAction("MyPropertyRequests_Pageload");
        }
    }
}