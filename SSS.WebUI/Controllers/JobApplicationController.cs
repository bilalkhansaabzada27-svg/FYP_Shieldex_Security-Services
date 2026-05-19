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
    public class JobApplicationController : Controller
    {
        // GET: JobApplication
        MyRepository _connection = new MyRepository();
        public ActionResult Index()
        {
            var list = _connection.GetJobApplicationList().OrderByDescending(a=>a.ApplicationID).ToList();
            return View(list);
        }

        public ActionResult Create(int id = 0)
        {
            //BindDropdown();
            if (id > 0)
            {
                var obj = _connection.GetJobApplicationList().Where(a => a.ApplicationID == id).FirstOrDefault();
                TempData["imageTemp"] = obj.ImageUpload;
                return View(obj);
            }
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(JobApplication jobapplication, HttpPostedFileBase Image, string[] PreferredShift, string[] SecuritySkills)
        {
            //BindDropdown();
            jobapplication.PreferredShifts = PreferredShift != null ? string.Join(",", PreferredShift) : null;
            jobapplication.SecuritySkills = SecuritySkills != null ? string.Join(",", SecuritySkills) : null;
            
         
            if (Image != null)
            {
                jobapplication.ImageUpload = UploadImage(AppConstants.GuardPhoto, Image);
            }
            else
            {
                jobapplication.ImageUpload = Convert.ToString(TempData["imageTemp"]);
            }

            if (jobapplication.ApplicationID > 0)
            {
                _connection.UpdateJobApplication(jobapplication);
            }
            else
            {
                _connection.InsertJobApplication(jobapplication);
            }

            return RedirectToAction("Thanks", "StaticPages");
        }

        public ActionResult JobApplicationDetail(int id=0)
        {
            var dtl = _connection.GetJobApplicationByID(id);
            if (dtl == null)
            {
                return HttpNotFound();
            }
            return View(dtl);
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