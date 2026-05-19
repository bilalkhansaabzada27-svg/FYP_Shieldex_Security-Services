using SSS.Repo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SSS.WebUI.Controllers
{
    public class OurServicesController : Controller
    {
        MyRepository _connection = new MyRepository();
        // GET: OurServices
        public ActionResult Index()
        {
            return View();
        }


        public ActionResult ServicesForFooter()
        {
            var list = _connection.ServicesForHomeFooter().OrderBy(a => a.SNO).ToList();
            return View(list);
        }

    }
}