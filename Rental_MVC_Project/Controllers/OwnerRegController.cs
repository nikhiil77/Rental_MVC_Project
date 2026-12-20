using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Rental_MVC_Project.Models;

namespace Rental_MVC_Project.Controllers
{
    public class OwnerRegController : Controller
    {
        MVC_Project_DBEntities dbobj = new MVC_Project_DBEntities();
        // GET: OwnerReg
        public ActionResult Insertowner_Pageload()
        {
            return View();
        }
        public ActionResult Insertowner_BtnClick(OwnerInsertCls clsobj)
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
                dbobj.sp_ownerReg(regid, clsobj.ownername, clsobj.phone, clsobj.address, clsobj.city);
                dbobj.sp_loginInsert(regid, clsobj.email, clsobj.pwd, "Owner");
                clsobj.ownermsg = "Successfully Registered";
                return View("Insertowner_Pageload", clsobj);
            }
            return View("Insertowner_Pageload", clsobj);
        }
    }
}