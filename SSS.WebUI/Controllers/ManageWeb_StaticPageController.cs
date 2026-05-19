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
    public class ManageWeb_StaticPageController : Controller
    {
        // GET: ManageWeb_StaticPage
        MyRepository _connection = new MyRepository();
        public ActionResult Index()
        {
            var list = _connection.GetWeb_StaticPageslist().OrderByDescending(a=>a.StaticPageID).ToList();
            return View(list);
        }

        public ActionResult Create(int id = 0)
        {
            if (id > 0)
            {
                var obj = _connection.GetWeb_StaticPageslist().Where(a => a.StaticPageID == id).FirstOrDefault();
                TempData["imageTemp"] = obj.Photo;
                return View(obj);
            }
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(Web_StaticPage staticPage, HttpPostedFileBase Image, HttpPostedFileBase StaicPageImages)
        {
            staticPage.CreatedDate = DateTime.Now;


            if (Image != null)
            {
                staticPage.Photo = UploadImage(AppConstants.GuardPhoto, Image);
            }
            else
            {
                staticPage.Photo = Convert.ToString(TempData["imageTemp"]);
            }

            if (staticPage.StaticPageID > 0)
            {
                _connection.UpdateWeb_StaticPage(staticPage);
            }
            else
            {
                _connection.InsertWeb_StaticPage(staticPage);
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