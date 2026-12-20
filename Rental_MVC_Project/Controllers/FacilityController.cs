using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Rental_MVC_Project.Models;

namespace Rental_MVC_Project.Controllers
{
    public class FacilityController : Controller
    {
        MVC_Project_DBEntities dbobj = new MVC_Project_DBEntities();
        // GET: Facility
        public ActionResult Insertfacility_Pageload()
        {
            return View();
        }
        public ActionResult Insertfacility_BtnClick(FacilityInsertCls clsobj)
        {
            if (ModelState.IsValid)
            {
                dbobj.sp_facilityInsert(clsobj.facilityname);
                clsobj.facilitymsg = "Successfully Inserted";
                return View("Insertfacility_Pageload", clsobj);
            }
            return View("Insertfacility_Pageload", clsobj);
        }
    }
}