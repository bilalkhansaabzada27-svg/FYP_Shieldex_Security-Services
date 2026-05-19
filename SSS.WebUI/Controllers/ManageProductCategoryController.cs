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
    public class ManageProductCategoryController : Controller
    {
        // GET: ManageProductCategory
        MyRepository _connection = new MyRepository();
        public ActionResult Index()
        {
            var list = _connection.GetCategories().OrderByDescending(a=>a.CategoryId).ToList();
            return View(list);
        }

        public ActionResult Create(int id = 0)
        {
            BindDropdown();
            if (id > 0)
            {
                var obj = _connection.GetCategories().Where(a => a.CategoryId == id).FirstOrDefault();
                TempData["imageTemp"] = obj.Photo;
                return View(obj);
            }
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(Categories category, HttpPostedFileBase Image)
        {
            BindDropdown();
            if (Image != null)
            {
                category.Photo = UploadImage(AppConstants.GuardPhoto, Image);
            }
            else
            {
                category.Photo = Convert.ToString(TempData["imageTemp"]);
            }

            if (category.CategoryId > 0)
            {
                _connection.UpdateCategory(category);
            }
            else
            {
                _connection.InsertCategory(category);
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


        public void BindDropdown()
        {
            var serCat = _connection.GetCategories().ToList();
            ViewBag.ParentCategory = new SelectList(serCat, "CategoryId", "CategoryTitle");
        }
    }
}