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
    public class ManageBlogCategController : Controller
    {

        // GET: ManageBlogCateg
        MyRepository _connection = new MyRepository();
        public ActionResult Index()
        {
            var list = _connection.GetBlogCategorylist().OrderByDescending(a=>a.Id).ToList();
            return View(list);
        }

        public ActionResult Create(int id = 0)
        {
            BindDropdown();
            if (id>0)
            {
                var obj = _connection.GetBlogCategorylist().Where(a => a.Id == id).FirstOrDefault();
                TempData["imageTemp"] = obj.ImageURL;
                return View(obj);
            }
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(BlogCategory blogcategory, HttpPostedFileBase Image)
        {
            BindDropdown();
            if (Image != null)
            {
                blogcategory.ImageURL = UploadImage(AppConstants.GuardPhoto, Image);
            }
            else
            {
                blogcategory.ImageURL = Convert.ToString(TempData["imageTemp"]);
            }

            if (blogcategory.Id > 0)
            {
                _connection.UpdateBlogCategory(blogcategory);
            }
            else
            {
                _connection.InsertBlogCategory(blogcategory);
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
            var serCat = _connection.GetBlogCategorylist().ToList();
            ViewBag.BlogParentCategory = new SelectList(serCat, "Id", "Title");
        }

    }
}