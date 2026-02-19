using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCTestApp.Models;

namespace MVCTestApp.Controllers
{
    public class DBInsertController : Controller
    {
        MVC_DB_ONEEntities dbobj = new MVC_DB_ONEEntities();
        // GET: DBInsert
        public ActionResult insert_pageload()//actions
        {
            return View();
        }
        public ActionResult insert_click(InsertCls clsobj)
        {
            if(ModelState.IsValid)
            {
                dbobj.sp_Reg(clsobj.Name, clsobj.Age, clsobj.Email);//get
                clsobj.message = "Insert successfully";
                return View("insert_pageload", clsobj);
            }
            return View("insert_pageload", clsobj);
        }
       
    }
}