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
    public class ManageBlogController : Controller
    {
        // GET: ManageBlog
        MyRepository _connection = new MyRepository();
        public ActionResult Index()
        {
            var list = _connection.GetBloglist().OrderByDescending(a=>a.Id).ToList();
            return View(list);
        }

        public ActionResult Delete(long id)
        {
            _connection.DeleteBlog(id);
            return RedirectToAction("Index");
        }


        public ActionResult Create(int id = 0)
        {
            BindDropdown();
            if (id > 0)
            {
                var obj = _connection.GetBloglist().Where(a => a.Id == id).FirstOrDefault();
                TempData["imageTemp"] = obj.ImageURL;
                return View(obj);
            }
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(Blog blog, HttpPostedFileBase Image)
        {
            BindDropdown();
            blog.CreatedDateTime = DateTime.Now;
            if (Image != null)
            {
                blog.ImageURL = UploadImage(AppConstants.GuardPhoto, Image);
            }
            else
            {
                blog.ImageURL = Convert.ToString(TempData["imageTemp"]);
            }

            if (blog.Id > 0)
            {
                _connection.UpdateBlogs(blog);
            }
            else
            {
                _connection.InsertBlogs(blog);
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