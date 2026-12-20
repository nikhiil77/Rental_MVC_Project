using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Rental_MVC_Project.Models;

namespace Rental_MVC_Project.Controllers
{
    public class AdminRegController : Controller
    {
        MVC_Project_DBEntities dbobj = new MVC_Project_DBEntities(); 
        // GET: AdminReg
        public ActionResult Insertadmin_Pageload()
        {
            return View();
        }
        public ActionResult Insertadmin_BtnClick(AdminInsertCls clsobj)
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
                dbobj.sp_adminReg(regid, clsobj.adminname, clsobj.phone);
                dbobj.sp_loginInsert(regid, clsobj.email, clsobj.pwd, "Admin");
                clsobj.adminmsg = "Successfully Registered";
                return View("Insertadmin_Pageload", clsobj);
            }
            return View("Insertadmin_Pageload", clsobj);
        }
    }
}