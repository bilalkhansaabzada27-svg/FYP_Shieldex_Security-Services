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
    public class ShopController : Controller
    {

        // GET: Shop
        MyRepository _connection = new MyRepository();
        public ActionResult Index(string Id)
        {
            int catId = 0;
            if (!string.IsNullOrEmpty(Id))
            {
                catId = Id.ToId(Id);
            }

            if (catId > 0)
            {
                var lst = _connection.GetProducts().ToList().Where(a => a.CategoryId == catId);
                return View(lst);
            }
            var list = _connection.GetProducts().ToList().OrderByDescending(a => a.ProductId);
            return View(list);
            //var list = _connection.GetProducts().ToList();
            //return View(list);
        }
        public ActionResult Product_detail(string Id)
        {
            int ID = Id.ToId(Id);
            if (TempData["SuccessMasg"] !=null)
            {
                ViewBag.Massage = TempData["SuccessMasg"].ToString();
            }
            var prodcut = _connection.GetProductById(ID);
            return View(prodcut);
        }
        public ActionResult ProductReviews(int Id)
        {
            var lst = _connection.GetProductReviews().Where(a => a.ProductId == Id).ToList();
            return View(lst);
        }

        public ActionResult PostProductReviews(int Id)
        {
            ProductReview obj = new ProductReview();
            obj.ProductId = Id;
            return View(obj);
        }

        [HttpPost]
        public ActionResult PostProductReviews(ProductReview mdl, int qualityrating, string review, string Name)
        {
            ProductReview rw = new ProductReview();
            rw.ProductId = mdl.ProductId;
            rw.Quality = qualityrating;
            rw.ProductReviews = review;
            rw.SummaryOfReview = String.Empty;
            rw.Price = 0;
            rw.Name = Name;
            _connection.InsertProductReview(rw);
            TempData["SuccessMasg"] = "Thank you for your valuable feedback.";
            return RedirectToAction("Product_detail", new { Id = "products-" + mdl.ProductId });
        }

        public ActionResult SidebarProductCategory()
        {
            var list = _connection.GetCategories().ToList().Take(5).OrderByDescending(a => a.CategoryId);
            return View(list);
        }



        public ActionResult RelatedProducts()
        {

            var list = _connection.GetProducts().OrderByDescending(a => a.ProductId).Take(5);
            return View(list);

        }
    }
}