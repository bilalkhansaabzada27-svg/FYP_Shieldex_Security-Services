using SSS.Common;
using SSS.Repo;
using SSS.Repo.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SSS.WebUI.Security;
namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageTestimonialController : Controller
    {
        // GET: ManageTestimonial
        MyRepository _connection = new MyRepository();
        public ActionResult Index()
        {
            var list = _connection.GetTestimonialsList().OrderByDescending(a=>a.TestimonialId).ToList();
            return View(list);
        }

        public ActionResult Create(int id = 0)
        {
            if (id > 0)
            {
                var obj = _connection.GetTestimonialsList().Where(a => a.TestimonialId == id).FirstOrDefault();
                TempData["imageTemp"] = obj.ImageURL;
                return View(obj);
            }
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(Testimonial testimonial, HttpPostedFileBase Image)
        {
            if (Image != null)
            {
                testimonial.ImageURL = UploadImage(AppConstants.GuardPhoto, Image);
            }
            else
            {
                testimonial.ImageURL = Convert.ToString(TempData["imageTemp"]);
            }

            if (testimonial.TestimonialId > 0)
            {
                _connection.UpdateTestimonial(testimonial);
            }
            else
            {
                _connection.InsertTestimonial(testimonial);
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