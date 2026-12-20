using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Rental_MVC_Project.Models;

namespace Rental_MVC_Project.Controllers
{
    public class CategoryController : Controller
    {
        MVC_Project_DBEntities dbobj = new MVC_Project_DBEntities();
        // GET: Category
        public ActionResult Insertcategory_Pageload()
        {
            return View();
        }
        public ActionResult Insertcategory_BtnClick(CategoryInsertCls clsobj)
        {
            if (ModelState.IsValid)
            {
                dbobj.sp_categoryInsert(clsobj.catname, clsobj.catdesc);
                clsobj.catmsg = "Successfully Inserted";
                return View("Insertcategory_Pageload", clsobj);
            }
            return View("Insertcategory_Pageload", clsobj);
        }
    }
}