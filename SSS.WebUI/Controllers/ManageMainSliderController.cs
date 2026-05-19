using SSS.Common;
using SSS.Repo;
using SSS.Repo.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SSS.WebUI.Controllers
{
    public class ManageMainSliderController : Controller
    {
        // GET: ManageMainSlider
        MyRepository _connection = new MyRepository();
        public ActionResult Index()
        {
            var list = _connection.GetMainSlider().OrderByDescending(a=>a.SliderId).ToList();
            return View(list);
        }

        public ActionResult Create(int id = 0)
        {
            if (id > 0)
            {
                var obj = _connection.GetMainSlider().Where(a => a.SliderId == id).FirstOrDefault();
                TempData["imageTemp"] = obj.ImageURL;
                return View(obj);
            }
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(MainSlider mainslider, HttpPostedFileBase Image)
        {
            if (Image != null)
            {
                mainslider.ImageURL = UploadImage(AppConstants.GuardPhoto, Image);
            }
            else
            {
                mainslider.ImageURL = Convert.ToString(TempData["imageTemp"]);
            }

            if (mainslider.SliderId > 0)
            {
                _connection.UpdateMainSlider(mainslider);
            }
            else
            {
                _connection.InsertMainSlider(mainslider);
            }

            return RedirectToAction("Index");
        }


        public string UploadImage(string path, HttpPostedFileBase image)
        {
            string result = string.Empty;
            if (path != string.Empty && image != null)
            {
                var fileName = BusinessManager.GetRandomNumber(10) + image.FileName;
                image.SaveAs(HttpContext.Server.MapPath(path) + fileName);
                result = fileName;
            }
            return result;
        }
    }
}