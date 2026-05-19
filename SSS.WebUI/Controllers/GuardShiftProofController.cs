using SSS.Common;
using SSS.EF;
using SSS.Repo;
using SSS.Repo.Model;
using SSS.WebUI.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;

namespace SSS.WebUI.Controllers
{
    public class GuardShiftProofController : Controller
    {
        MyRepository _connection = new MyRepository();

        // GET: GuardShiftProof
        public ActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public ActionResult Bind()
        {
            var shiftProofs = _connection.GetAllShiftProof();
            return View(shiftProofs);
        }
        [HttpGet]
        public ActionResult Create(int id = 0)
        {
            GuardShiftProof model = new GuardShiftProof();
            DindDropdown();
            if (id > 0)
            {
                model = _connection.GetShiftProofById(id);

                return View(model); 
            }
            return View(model); 
        }
        [HttpPost]
        public ActionResult Create(GuardShiftProof shiftProof, HttpPostedFileBase PostedPictureURL)
        {
                if (PostedPictureURL != null)
                {
                    shiftProof.PictureURL = UploadImage(AppConstants.GuardPhoto, PostedPictureURL);
                }
            shiftProof.GuardID = CookieHandler.Guards_ID;
            shiftProof.UploadTimestamp = DateTime.Now;
            if (shiftProof.DisplayId != null)
            {
                string[] l2 = shiftProof.DisplayId.Split('-');
                shiftProof.ClientID = Convert.ToInt32(l2[0]);
                shiftProof.ShiftID = Convert.ToInt32(l2[1]);
            }
            if (shiftProof.ShiftProofID > 0)
                {
                    _connection.UpdateShiftProof(shiftProof);
                }
            else
            {
                _connection.InsertShiftProof(shiftProof);
            }

            return RedirectToAction("Index"); // Redirect to the index page
        }
        public ActionResult DeleteShiftProof(int id)
        {
            _connection.DeleteShiftProof(id);
            return RedirectToAction("Index"); // Redirect to the index page
        }
        public void DindDropdown()
        {
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            long GuardID = CookieHandler.Guards_ID;

            //var gaurdslists = _connection.ScheduleGuards(OrganizationID, BranchID, ClientID).ToList();
            //List<SelectListItem> scheduleguardList = new SelectList(gaurdslists, "Guards_ID", "GuardName").ToList();
            //ViewBag.ScheduleGuards = scheduleguardList;

            var shiftsdropdown = _connection.GetClientDropdownByGuardID(OrganizationID, BranchID, GuardID).ToList();
            List<SelectListItem> clientshifts = new SelectList(shiftsdropdown, "DisplayId", "DisplayTitle").ToList();
            ViewBag.clientshiftsdropdown = clientshifts;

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