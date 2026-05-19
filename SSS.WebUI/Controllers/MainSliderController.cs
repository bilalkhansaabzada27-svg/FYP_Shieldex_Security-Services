using SSS.Repo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SSS.WebUI.Controllers
{
    public class MainSliderController : Controller
    {
        // GET: MainSlider
        MyRepository _connection = new MyRepository();
        public ActionResult Index()
        {

            var list = _connection.GetMainSlider();
            return View(list);
        }
    }
}