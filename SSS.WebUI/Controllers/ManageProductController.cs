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
    public class ManageProductController : Controller
    {
        // GET: ManageProduct
        MyRepository _connection = new MyRepository();
        public ActionResult Index()
        {
            var list = _connection.GetProducts().OrderByDescending(a=>a.ProductId).ToList();
            return View(list);
        }

        public ActionResult Create(int id = 0)
        {
            BindDropdown();
            if (id > 0)
            {
                var obj = _connection.GetProducts().Where(a => a.ProductId == id).FirstOrDefault();
                TempData["imageTemp"] = obj.ProductImage;
                return View(obj);
            }
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(Products product, HttpPostedFileBase Image)
        {
            product.CreatedDate = DateTime.Now;
            BindDropdown();
            if (Image != null)
            {
                product.ProductImage = UploadImage(AppConstants.GuardPhoto, Image);
            }
            else
            {
                product.ProductImage = Convert.ToString(TempData["imageTemp"]);
            }

            if (product.ProductId > 0)
            {
                _connection.UpdateProduct(product);
            }
            else
            {
                _connection.InsertProduct(product);
            }

            return RedirectToAction("Index");
        }


        // CRUD of Product Status

        public ActionResult ProductStatuslist()
        {
            var list = _connection.GetProductStatuses().ToList();
            return View(list);
        }

        public ActionResult CreateProductStatus(int id = 0)
        {
            BindDropdown();
            if (id > 0)
            {
                var obj = _connection.GetProductStatuses().Where(a => a.Id == id).FirstOrDefault();            
                return View(obj);
            }
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult CreateProductStatus(ProductStatus productStatus)
        {
            if (productStatus.Id > 0)
            {
                _connection.UpdateProductStatus(productStatus);
            }
            else
            {
                _connection.InsertProductStatus(productStatus);
            }

            return RedirectToAction("Index");
        }


        // CRUD of Product Status End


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