using SSS.Common;
using SSS.Repo;
using SSS.Repo.Model;
using SSS.Repository.Implementation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SSS.WebUI.Security;
namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageIncidentReportController : Controller
    {
        // GET: ManageIncidentReport
        MyRepository _connection = new MyRepository();
        private readonly UnitOfWork _uow = new UnitOfWork();
        
        public ActionResult Index()
        {
            //int BranchId = 0;
            //int OrganizationId = 0;
            int Guards_ID = 0;
            if (CookieHandler.Guards_ID > 0 && CookieHandler.GuardsTypeID == (int)EnumguardType.SecurityGuards || CookieHandler.GuardsTypeID == (int)EnumguardType.ArmedSecurityGaurd || CookieHandler.GuardsTypeID == (int)EnumguardType.UnarmedSecurityGuard || CookieHandler.GuardsTypeID == (int)EnumguardType.BodyGuard)
            {
                Guards_ID = CookieHandler.Guards_ID;
                var lst = _connection.GetIncidentReports().Where(a=>a.Guards_ID == Guards_ID).OrderByDescending(a => a.IncidentReportID).ToList();
                return View(lst);
            }
            //if(Session[SessionKeyItems.BranchID] != null)
            //{
            //    BranchId = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}
            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    OrganizationId = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            int OrganizationId = CookieHandler.OrganizationId;
            int BranchId = CookieHandler.BranchId;
            var list = _connection.GetIncidentReports().Where(a=>a.Branch_ID == BranchId && a.Organization_ID == OrganizationId).OrderByDescending(a => a.IncidentReportID).ToList();
            return View(list);
        }

        public ActionResult Create(int id = 0)
        {
            BindDropDown();
            if (id > 0)
            {
                var obj = _connection.GetIncidentReports().Where(a => a.IncidentReportID == id).FirstOrDefault();
                obj.GuardName = obj.Guards_ID + "-" + obj.GuardName;
                TempData["imageTemp"] = obj.Signature;
                return View(obj);
            }
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(IncidentReport incidentReport, HttpPostedFileBase G_Image, string BriefDescriptionInformationOnAdditionalPage, string InjuriesInformationOnAdditionalPage, string EmergencyInformationOnAdditionalPage)
        {
            
            BindDropDown();
            incidentReport.CreatedDateTime = DateTime.Now;
            incidentReport.Date = DateTime.Today;

            var guardDetail = _connection.GetGuardDetailbyIds(Convert.ToInt32(incidentReport.Guards_ID));
            if(guardDetail != null)
            {
                incidentReport.GuardName = guardDetail.GuardName;
            }
            //if (incidentReport.GuardName != null)
            //{
            //    string[] ext = incidentReport.GuardName.Split('-');
            //    incidentReport.Guards_ID = Convert.ToInt32(ext[0].ToString());
            //    incidentReport.GuardName = ext[1].ToString();

            //}
            int Organization_ID = 0;
            int Branch_ID = 0;
            int LoginUserID = 0;
            if (string.Equals(BriefDescriptionInformationOnAdditionalPage, "yes", StringComparison.OrdinalIgnoreCase))
            {
                incidentReport.BriefDescriptionInformationOnAdditionalPage = true;
            }
            else
            {
                incidentReport.BriefDescriptionInformationOnAdditionalPage = false;
            }
            if (string.Equals(InjuriesInformationOnAdditionalPage, "yes", StringComparison.OrdinalIgnoreCase))
            {
                incidentReport.InjuriesInformationOnAdditionalPage = true;
            }
            else
            {
                incidentReport.InjuriesInformationOnAdditionalPage = false;
            }
            if (string.Equals(EmergencyInformationOnAdditionalPage, "yes", StringComparison.OrdinalIgnoreCase))
            {
                incidentReport.EmergencyInformationOnAdditionalPage = true;
            }
            else
            {
                incidentReport.EmergencyInformationOnAdditionalPage = false;
            }

                Organization_ID = CookieHandler.OrganizationId;
           
                Branch_ID = CookieHandler.BranchId;
           
                LoginUserID = Convert.ToInt32(CookieHandler.LoginUserId);
            
            incidentReport.Branch_ID = Branch_ID;
            incidentReport.Organization_ID = Organization_ID;
            incidentReport.CreatedByUserId = LoginUserID;

            if(incidentReport.Post != null && incidentReport.Post.Contains("-"))
            {
                string[] pt = incidentReport.Post.Split('-');
                incidentReport.Post = pt[1].ToString();
            }
            if (G_Image != null)
            {
                incidentReport.Signature = UploadImage(AppConstants.GuardPhoto, G_Image);
            }
            else
            {
                incidentReport.Signature = Convert.ToString(TempData["imageTemp"]);
            }
            if (incidentReport.IncidentReportID > 0)
            {
                _connection.UpdateIncidentReport(incidentReport);
            }
            else
            {
                _connection.InsertIncidentReport(incidentReport);
            }
         

            SystemNotification notification = new SystemNotification();
            notification.AssignedToUserId = Convert.ToInt32(incidentReport.Guards_ID);
            notification.CreatedByUserId = LoginUserID;
            notification.BranchID = Branch_ID;
            notification.OrganizationID = Organization_ID;
            notification.CreateDateTime = DateTime.Now;
            notification.NotificationType = "Report Submission Notification.";
            notification.Message = "You have received an Incident Report.";
            _connection.InsertSystemNotification(notification);
            return RedirectToAction("Index");
        }
        public ActionResult IncidentReportForGuards()
        {
            int guardID = CookieHandler.Guards_ID;
            var list = _connection.GetIncidentReports().Where(a => a.IncidentReportID == guardID).ToList();
            return View(list);
        }
        public string UploadImage(string path, HttpPostedFileBase image)
        {
            string result = string.Empty;
            if (path != string.Empty && image != null)
            {
                var fileName = BusinessManager.GetRandomNumber(10) +  DateTime.Now.ToString("yyyyMMddHHmmssfff") + image.FileName;
                image.SaveAs(HttpContext.Server.MapPath(path) + fileName);
                result = fileName;
            }
            return result;
        }

        private void BindDropDown()
        {
            //int OrganizationID = 0;
            //int BranchID = 0;
            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    OrganizationID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    BranchID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}

            //var guard = _uow.GuardDropDownRepository.GetFromProc("GuardDropDown " + OrganizationID + "," + BranchID);
            //List<SelectListItem> guardList = new SelectList(guard, "Guards_ID", "GuardName").ToList();
            //ViewBag.Guards = guardList;

            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            List<sp_getSupervisorsByOrgandBranch> Glist = new List<sp_getSupervisorsByOrgandBranch>();
            Glist = _connection.sp_getSupervisorsByOrgandBranch(OrganizationID, BranchID, (int)EnumguardType.SecurityGuards).ToList();
            var Guradlist = new SelectList(Glist, "Guards_ID", "GuradName").ToList();
            ViewBag.ViolationCategory = Guradlist;

            var clientScheduleDropdownV1 = _connection.GetSP_ScheduleDropdown(BranchID, OrganizationID).ToList();
            ViewBag.ClientScheduleListwithShiftlist = new SelectList(clientScheduleDropdownV1, "DispalyTitle", "DispalyTitle");

            //var ViolationCat = _connection.GetSP_GuardViolations(Branch_ID).ToList();
            //ViewBag.ViolationCategory = new SelectList(ViolationCat, "Id", "Title");
        }
        public ActionResult PrintIncidentReport(int id=0)
        {
            //int OrganizationID = 0;
            //int BranchID = 0;


            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    OrganizationID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    BranchID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}

            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;

            // var list = _connection.GetVehicleInspectionReportlist().OrderByDescending(a => a.VehicleInspectionReportID).ToList();
            var md = _connection.GetIncidentReports().Where(a => a.IncidentReportID == id).FirstOrDefault();
            return View(md);
        }
    }
}