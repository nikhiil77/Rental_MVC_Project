using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Rental_MVC_Project.Models;

namespace Rental_MVC_Project.Controllers
{
    public class ManagePropertyController : Controller
    {
        GetPropertyDB DBclsobj = new GetPropertyDB();
        MVC_Project_DBEntities dbobj = new MVC_Project_DBEntities();
        // GET: ManageProperty
        public ActionResult PendingProperties_Pageload()
        {
            List<PendingPropertyCls> pendinglist = DBclsobj.GetPendingProperties();
            return View(pendinglist);
        }
        public ActionResult ApproveProperty(int id)
        {
            dbobj.sp_approveProperty(id);
            return RedirectToAction("PendingProperties_Pageload");
        }

        public ActionResult RejectProperty(int id)
        {
            dbobj.sp_rejectProperty(id);
            return RedirectToAction("PendingProperties_Pageload");
        }
    }
}