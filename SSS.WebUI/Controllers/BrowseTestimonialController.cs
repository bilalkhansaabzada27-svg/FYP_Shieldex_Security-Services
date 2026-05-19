using SSS.Repo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SSS.WebUI.Controllers
{
    public class BrowseTestimonialController : Controller
    {
        // GET: BrowseTestimonial
        MyRepository _connection = new MyRepository();
        public ActionResult Index()
        {
            var list = _connection.GetTestimonialsList().Take(4);
            return View(list);
        }
    }
}