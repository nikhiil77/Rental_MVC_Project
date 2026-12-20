using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Rental_MVC_Project.Models;

namespace Rental_MVC_Project.Controllers
{
    public class LoginController : Controller
    {
        MVC_Project_DBEntities dbobj = new MVC_Project_DBEntities();
        // GET: Login
        public ActionResult Login_Pageload()
        {
            return View();
        }
        public ActionResult AdminHome()
        {
            return View();
        }
        public ActionResult OwnerHome()
        {
            return View();
        }
        public ActionResult Login_BtnClick(LoginCls clsobj)
        {
            if (ModelState.IsValid)
            {
                var val = dbobj.sp_CountIdLogin(clsobj.email, clsobj.pwd).First();
                if (val == 1)
                {
                    var uid = dbobj.sp_LoginId(clsobj.email, clsobj.pwd).FirstOrDefault();
                    Session["uid"] = uid;
                    var lt = dbobj.sp_loginType(clsobj.email, clsobj.pwd).FirstOrDefault();
                    if (lt == "Admin")
                    {
                        return RedirectToAction("AdminHome");
                    }
                    else if (lt == "Owner")
                    {
                        return RedirectToAction("OwnerHome");
                    }
                    else if (lt == "Renter")
                    {
                        return RedirectToAction("RenterHome_Pageload", "Renter");
                    }
                }
                else
                {
                    ModelState.Clear();
                    clsobj.msg = "Invalid email and password";
                    return View("Login_Pageload", clsobj);
                }
            }
            else
            {
                ModelState.Clear();
                clsobj.msg = "Invalid email and password";
                return View("Login_Pageload", clsobj);
            }
            return View("Login_Pageload", clsobj);
        }
    }
}