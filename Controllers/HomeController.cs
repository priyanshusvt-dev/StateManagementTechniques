using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace SessionLoginLogout.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            ViewData["Var1"] = "Data Comes from viewdata";
            ViewBag.Var2 = "Data Comes from viewbag";
            TempData["Var3"] = "Data Comes from tempdata";
            Session["Var4"] = "Data comes from Session";

            string[] students = { "Amit", "Anuj", "Akash", "Abhay" };
            Session["var5"] = students;

            return View();
        }
        public ActionResult About()
        {
            if (Session["var4"] != null)
            {
                Session["var4"].ToString();
            }
            return View();
        }
        public ActionResult Contact()
        {
            if (Session["var4"] != null)
            {
                Session["var4"].ToString();
            }
            return View();
        }
    }
}