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
    public class ManageProductReviewsController : Controller
    {
        // GET: ManageProductReviews
        MyRepository _connection = new MyRepository();
        public ActionResult Index()
        {
            var list = _connection.GetProductReviews().OrderByDescending(a=>a.ProductReviewId).ToList();
            return View(list);
        }

        public ActionResult Create(int id = 0)
        {
            if (id > 0)
            {
                var obj = _connection.GetProductReviews().Where(a => a.ProductReviewId == id).FirstOrDefault();
                return View(obj);
            }
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(ProductReview productReview)
        {
            productReview.CreatedDate = DateTime.Now;

            if (productReview.ProductReviewId > 0)
            {
                _connection.UpdateProductReview(productReview);
            }
            else
            {
                _connection.InsertProductReview(productReview);
            }

            return RedirectToAction("Index");
        }


    }
}