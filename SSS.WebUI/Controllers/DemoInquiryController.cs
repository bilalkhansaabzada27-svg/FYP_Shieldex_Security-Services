using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using SSS.Repo;
using SSS.Repo.Model;

namespace SSS.WebUI.Controllers
{
    public class DemoInquiryController : Controller
    {
        // GET: DemoInquiry
        MyRepository _connection = new MyRepository();

        public ActionResult Index()
        {
            var inq = _connection.GetDemo_Inquiry();
            return View(inq);
        }

        public ActionResult Create(int id = 0)
        {
            var obj = _connection.GetDemo_Inquiry().Where(a => a.Inquiry_ID == id).FirstOrDefault();
            return View(obj);
        }

        [HttpPost]
        public ActionResult Create(Demo_Inquiry demo_inquiry)
        {
            demo_inquiry.CreatedDateTime = DateTime.Now;
            if (demo_inquiry.Inquiry_ID > 0)
            {
                _connection.UpdateDemo_Inquiry(demo_inquiry);
            }
            else
            {
                _connection.InsertDemo_Inquiry(demo_inquiry);
            }

            return RedirectToAction("Index", "ManageDashboard");
        }

    }
}