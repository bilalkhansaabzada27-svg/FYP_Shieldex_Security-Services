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
    public class ManageOurServicesController : Controller
    {
        // GET: ManageOurServices
        MyRepository _connection = new MyRepository();
        public ActionResult Index()
        {
            var list = _connection.GetOurServicesList().ToList();
            return View(list);
        }

        public ActionResult Create(int id = 0)
        {
            if (id > 0)
            {
                var obj = _connection.GetOurServicesList().Where(a => a.Id == id).FirstOrDefault();
                TempData["imageTemp"] = obj.ImageURL;
                return View(obj);
            }
            return View();
        }

        [HttpPost]
        public ActionResult Create(OurServices ourservice, HttpPostedFileBase Image)
        {
           
            if (Image != null)
            {
                ourservice.ImageURL = UploadImage(AppConstants.GuardPhoto, Image);
            }
            else
            {
                ourservice.ImageURL = Convert.ToString(TempData["imageTemp"]);
            }

            if (ourservice.Id > 0)
            {
                _connection.UpdateOurServices(ourservice);
            }
            else
            {
                _connection.InsertOurServices(ourservice);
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