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
    public class ManageBlogCommentsController : Controller
    {
        // GET: ManageBlogComments
        MyRepository _connection = new MyRepository();
            public ActionResult Index()
            {
                var list = _connection.GetBlogCommentslist().OrderByDescending(a=>a.Id).ToList();
                return View(list);
            }

        [HttpPost]
        public ActionResult DeleteBlogs(List<int> id)
        {
            if (id != null && id.Count > 0)
            {
                foreach (var ID in id)
                {
                    _connection.DeleteBlogComments(ID);
                }
            }
            return RedirectToAction("Index");
        }



        public ActionResult Create(int id = 0)
            {
                
                    var obj = _connection.GetBlogCommentslist().Where(a => a.Id == id).FirstOrDefault();
               
                return View(obj);
            }

            [HttpPost]
        public ActionResult Create(BlogComments blogcomment, bool? IsApproved)
        {
            blogcomment.CreatedDate = DateTime.Now;

            if (blogcomment.Id > 0)
            {
                _connection.UpdateBlogComments(blogcomment);
            }
            else
            {
                _connection.InsertBlogComments(blogcomment);
            }

            if (IsApproved.HasValue && IsApproved.Value)
            {
                blogcomment.IsApproved = false;
            }
            else
            {
                
                blogcomment.IsApproved = true;
            }

            return RedirectToAction("Index");
        }


    }

}