using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Rental_MVC_Project.Models;

namespace Rental_MVC_Project.Controllers
{
    public class PropertyRequestController : Controller
    {
        MVC_Project_DBEntities dbobj = new MVC_Project_DBEntities();
        PropertyRequestDB requestDB = new PropertyRequestDB();
        // GET: PropertyRequest
        public ActionResult IncomingRequests_Pageload()
        {
            int ownerid = Convert.ToInt32(Session["uid"]);
            List<PropertyRequestCls> requestlist = requestDB.GetOwnerRequests(ownerid);
            return View(requestlist);
        }
        public ActionResult ReviewRequest_Pageload(int id)
        {
            int ownerid = Convert.ToInt32(Session["uid"]);
            var request = requestDB.GetOwnerRequests(ownerid).Where(x => x.requestid == id).FirstOrDefault();
            if (request == null)
            {
                return HttpNotFound();
            }
            return View(request);
        }
        public ActionResult AcceptRequest_Pageload(int id)
        {
            int ownerid = Convert.ToInt32(Session["uid"]);
            var request = requestDB.GetOwnerRequests(ownerid).Where(x => x.requestid == id && x.status == "Pending").FirstOrDefault();
            if (request == null)
            {
                return HttpNotFound();
            }
            return View(request);
        }
        public ActionResult RejectRequest_Pageload(int id)
        {
            int ownerid = Convert.ToInt32(Session["uid"]);
            var request = requestDB.GetOwnerRequests(ownerid).Where(x => x.requestid == id && x.status == "Pending").FirstOrDefault();
            if (request == null)
            {
                return HttpNotFound();
            }
            return View(request);
        }
        public ActionResult AcceptRequest_Click(PropertyRequestCls ob)
        {
            int ownerid = Convert.ToInt32(Session["uid"]);
            if (string.IsNullOrWhiteSpace(ob.ownerresponse) || !ob.visitdate.HasValue || !ob.visittime.HasValue)
            {
                return RedirectToAction("AcceptRequest_Pageload",new { id = ob.requestid });
            }
            var request = dbobj.PropertyRequests.Where(x => x.RequestId == ob.requestid && x.Status == "Pending").FirstOrDefault();
            if (request == null)
            {
                return HttpNotFound();
            }
            var property = dbobj.Properties.Where(x => x.PropertyId == request.PropertyId &&x.OwnerId == ownerid).FirstOrDefault();
            if (property == null)
            {
                return HttpNotFound();
            }
            request.Status = "Accepted";
            request.OwnerResponse = ob.ownerresponse;
            request.VisitDate = ob.visitdate;
            request.VisitTime = ob.visittime;
            dbobj.SaveChanges();
            return RedirectToAction("IncomingRequests_Pageload");
        }
        public ActionResult RejectRequest_Click(PropertyRequestCls ob)
        {
            int ownerid = Convert.ToInt32(Session["uid"]);
            if (string.IsNullOrWhiteSpace(ob.ownerresponse))
            {
                return RedirectToAction("RejectRequest_Pageload",new { id = ob.requestid });
            }
            var request = dbobj.PropertyRequests.Where(x => x.RequestId == ob.requestid && x.Status == "Pending").FirstOrDefault();
            if (request == null)
            {
                return HttpNotFound();
            }
            var property = dbobj.Properties.Where(x => x.PropertyId == request.PropertyId &&x.OwnerId == ownerid).FirstOrDefault();
            if (property == null)
            {
                return HttpNotFound();
            }
            request.Status = "Rejected";
            request.OwnerResponse = ob.ownerresponse;
            request.VisitDate = null;
            request.VisitTime = null;
            dbobj.SaveChanges();
            return RedirectToAction("IncomingRequests_Pageload");
        }
    }
}