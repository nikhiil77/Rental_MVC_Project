using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Rental_MVC_Project.Models;

namespace Rental_MVC_Project.Controllers
{
    public class RenterRegController : Controller
    {
        MVC_Project_DBEntities dbobj = new MVC_Project_DBEntities();
        // GET: RenterReg
        public ActionResult Insertrenter_Pageload()
        {
            return View();
        }

        public ActionResult Insertrenter_BtnClick(RenterInsertCls clsobj)
        {
            if (ModelState.IsValid)
            {
                var getmaxid = dbobj.sp_MaxIdLogin().FirstOrDefault();
                int mid = Convert.ToInt32(getmaxid);
                int regid=0;
                if (mid == 0)
                {
                    regid = 1;
                }
                else
                {
                    regid = mid + 1;
                }
                dbobj.sp_renterReg(regid, clsobj.rentername, clsobj.phone, clsobj.address, clsobj.city);
                dbobj.sp_loginInsert(regid, clsobj.email, clsobj.pwd, "Renter");
                clsobj.rentermsg = "Successfully Registered";
                return View("Insertrenter_Pageload", clsobj);
            }
            return View("Insertrenter_Pageload", clsobj);
        }
    }
}