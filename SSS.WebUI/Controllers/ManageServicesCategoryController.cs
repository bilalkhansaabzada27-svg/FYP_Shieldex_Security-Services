using SSS.Common;
using SSS.Repo;
using SSS.Repo.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SSS.WebUI.Security;

namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageServicesCategoryController : Controller
    {
        // Repository instance
        MyRepository _connection = new MyRepository();

        // GET: ManageServicesCategory
        public ActionResult Index()
        {
            try
            {
                var list = _connection.GetServicesCategoryList()?.OrderBy(a => a.SNO).ToList();
                return View(list);
            }
            catch (Exception ex)
            {
                // Log exception here
                TempData["ErrorMessage"] = "An error occurred while fetching the services category list.";
                return View(new List<ServicesCategory>());
            }
        }

        public ActionResult Create(int id = 0)
        {
            try
            {
                BindDropdown();
                if (id > 0)
                {
                    var obj = _connection.GetServicesCategoryList()?.FirstOrDefault(a => a.Id == id);
                    if (obj == null)
                    {
                        TempData["ErrorMessage"] = "Service category not found.";
                        return RedirectToAction("Index");
                    }
                    TempData["imageTemp"] = obj.ImageURL;
                    return View(obj);
                }
                return View();
            }
            catch (Exception ex)
            {
                // Log exception here
                TempData["ErrorMessage"] = "An error occurred while loading the create view.";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(ServicesCategory servicescategory, HttpPostedFileBase Image)
        {
            try
            {
                BindDropdown();

                if (Image != null)
                {
                    servicescategory.ImageURL = UploadImage(AppConstants.GuardPhoto, Image);
                }
                else
                {
                    servicescategory.ImageURL = Convert.ToString(TempData["imageTemp"]);
                }

                if (servicescategory.Id > 0)
                {
                    _connection.UpdateServicesCategory(servicescategory);
                }
                else
                {
                    _connection.InsertServicesCategory(servicescategory);
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                // Log exception here
                TempData["ErrorMessage"] = "An error occurred while saving the service category.";
                return View(servicescategory);
            }
        }
        public ActionResult Delete(int id)
        {
            if(id != null)
            {
                _connection.DeleteServicesCategoryByID(id);

            }
            return RedirectToAction("Index");
        }

            public void BindDropdown()
        {
            try
            {
                var serCat = _connection.GetServicesCategoryList()
                                        ?.Where(a => a.ParentId == null || a.ParentId == 0)
                                        .ToList();
                ViewBag.ServiceParentCategory = new SelectList(serCat, "Id", "Title");
            }
            catch (Exception ex)
            {
                // Log exception here
                ViewBag.ServiceParentCategory = new SelectList(new List<ServicesCategory>(), "Id", "Title");
            }
        }

        public ActionResult ServicesImages(int id = 0)
        {
            try
            {
                bindDropdown();
                var obj = new ServiceImage { ServiceId = id };
                return View(obj);
            }
            catch (Exception ex)
            {
                // Log exception here
                TempData["ErrorMessage"] = "An error occurred while loading the services images view.";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public ActionResult ServicesImages(ServiceImage serviceImage, HttpPostedFileBase Image)
        {
            bindDropdown();
            try
            {
                if (Image != null)
                {
                    serviceImage.ImageURL = UploadImage(AppConstants.GuardPhoto, Image);
                }
                else
                {
                    serviceImage.ImageURL = Convert.ToString(TempData["imageTemp"]);
                }

                if (serviceImage.ServiceImageId > 0)
                {
                    _connection.UpdateServiceImage(serviceImage);
                }
                else
                {
                    _connection.InsertServiceImage(serviceImage);
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                // Log exception here
                TempData["ErrorMessage"] = "An error occurred while saving the service image.";
                return View(serviceImage);
            }
        }

        public void bindDropdown()
        {
            try
            {
                var servicelist = _connection.GetServicesCategoryList()?.OrderBy(a => a.SNO).ToList();
                ViewBag.ServiceImageCategory = new SelectList(servicelist, "Id", "Title");
            }
            catch (Exception ex)
            {
                // Log exception here
                ViewBag.ServiceImageCategory = new SelectList(new List<ServicesCategory>(), "Id", "Title");
            }
        }

        public string UploadImage(string path, HttpPostedFileBase image)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(path) && image != null)
                {
                    var fileName = BusinessManager.GetRandomNumber(10) + Path.GetFileName(image.FileName);
                    var savePath = Path.Combine(HttpContext.Server.MapPath(path), fileName);

                    image.SaveAs(savePath);
                    return fileName;
                }
                return string.Empty;
            }
            catch (Exception ex)
            {
                // Log exception here
                return string.Empty;
            }
        }
    }
}
