using SSS.Common;
using SSS.Repo;
using SSS.Repo.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SSS.EF;
using SSS.Repository.Implementation;
using SSS.WebUI.Security;
namespace SSS.WebUI.Controllers
{
    [SessionExpire]
    public class ManageEmployeeViolationsController : Controller
    {
        int Branch_ID = 0;
        int Organization_Id = 0;
        int CreatedByUserProfile_ID = 0;
        int Guard_Id = 0;
        // GET: ManageEmployeeViolations
        MyRepository _connection = new MyRepository();
        public ActionResult Index()
        {


            int Guards_ID = 0;
            if (CookieHandler.Guards_ID > 0 && CookieHandler.GuardsTypeID == (int)EnumguardType.SecurityGuards || CookieHandler.GuardsTypeID == (int)EnumguardType.ArmedSecurityGaurd || CookieHandler.GuardsTypeID == (int)EnumguardType.UnarmedSecurityGuard || CookieHandler.GuardsTypeID == (int)EnumguardType.BodyGuard)
            {
                Guards_ID = CookieHandler.Guards_ID;
                var list = _connection.GetEmployeeViolation().Where(a=>a.GuardId == Guards_ID).ToList();
                return View(list);
            }

            Branch_ID = CookieHandler.BranchId;
            Organization_Id = CookieHandler.OrganizationId;
            
            var lst = _connection.GetEmployeeViolation().Where(a => a.BranchId == Branch_ID && a.OrganizationId == Organization_Id).ToList();
            return View(lst);
        }
        
        public ActionResult Create(int id = 0)
        {
            BindDropdown();
            if (id > 0)
            {
                var edtList = _connection.GetEmployeeViolation().FirstOrDefault(a => a.EmployeeViolationID == id);
                TempData["imageTemp"] = edtList.Signature;
                TempData["ImageTempemp"] = edtList.EmployeeSignature;
                return View(edtList);
            }
            return View();
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(EmployeeViolations model, HttpPostedFileBase ImageFile, HttpPostedFileBase Images)
        {
            int guardID = 0;
            int shiftTypeID = 0;
            int clientID = 0;
            string[] l2 = model.ClientIDandShiftIDandGuardID.Split('-');
            guardID = Convert.ToInt32(l2[0].ToString());
            clientID = Convert.ToInt32(l2[1].ToString());
            shiftTypeID = Convert.ToInt32(l2[2].ToString());
            Guard_Id = guardID;
            
            Branch_ID = CookieHandler.BranchId;
            
            Organization_Id = CookieHandler.OrganizationId;
            
            if (CookieHandler.LoginUserId > 0)
            {
                CreatedByUserProfile_ID = Convert.ToInt32(CookieHandler.LoginUserId);
            }
            model.ClientId = clientID;
            model.ShiftTypeId = shiftTypeID;
            model.CreatedDate = DateTime.Now;
            model.BranchId = Branch_ID;
            model.OrganizationId = Organization_Id;
            model.CreatedByUserProfileId = CreatedByUserProfile_ID;
            model.GuardId = Guard_Id;
            
            if (ImageFile != null)
            {
                model.Signature = UploadImage(AppConstants.GuardPhoto, ImageFile);                
            }
            else
            {
                model.Signature = Convert.ToString(TempData["imageTemp"]);               
            }
            if (Images != null)
            {
                model.EmployeeSignature = UploadImage(AppConstants.GuardPhoto, Images);
            }
            else
            {
                model.EmployeeSignature = Convert.ToString(TempData["ImageTempemp"]);
            }
            if (model.EmployeeViolationID > 0 ) 
            {
                _connection.UpdateEmployeeViolation(model);
            }
            else
            {
                _connection.InsertEmployeeViolation(model);
            }
          

            SystemNotification notification = new SystemNotification();
            notification.AssignedToUserId = model.GuardId;
            notification.CreatedByUserId = CreatedByUserProfile_ID;
            notification.BranchID = Branch_ID;
            notification.OrganizationID = Organization_Id;
            notification.CreateDateTime = DateTime.Now;
            notification.NotificationType = "Report Submission Notification.";
            notification.Message = "You have received an Employee Violation Report.";
            _connection.InsertSystemNotification(notification);
            return RedirectToAction("Index");
        }
        public ActionResult EmployeeViolations()
        {
            int Guard_ID = CookieHandler.Guards_ID;
            var freshList = _connection.GetEmployeeViolation().Where(a => a.GuardId == Guard_ID).ToList();
            return View(freshList);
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
            Branch_ID = CookieHandler.BranchId;
            var ViolationCat = _connection.GetSP_GuardViolations(Branch_ID).ToList();
            ViewBag.ViolationCategory = new SelectList(ViolationCat, "Id", "Title");
        }
    }
}