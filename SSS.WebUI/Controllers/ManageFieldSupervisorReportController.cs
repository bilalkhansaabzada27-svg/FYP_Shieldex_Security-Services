using SSS.Common;
using SSS.Repo;
using SSS.Repo.Model;
using SSS.WebUI.Security;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageFieldSupervisorReportController : Controller
    {
        MyRepository _connection = new MyRepository();

        public ActionResult Index()
        {
            int BranchId = 0;
            int OrganizationId = 0;
            int Guards_ID = 0;
            if (CookieHandler.Guards_ID > 0 && CookieHandler.GuardsTypeID == (int)EnumguardType.SecurityGuards || CookieHandler.GuardsTypeID == (int)EnumguardType.ArmedSecurityGaurd || CookieHandler.GuardsTypeID == (int)EnumguardType.UnarmedSecurityGuard || CookieHandler.GuardsTypeID == (int)EnumguardType.BodyGuard)
            {
                Guards_ID = CookieHandler.Guards_ID;
                var lst = _connection.GetFieldSupervisorReport().Where(a => a.Guards_ID == Guards_ID).ToList();
                return View(lst);
            }
            BranchId = CookieHandler.BranchId;
            OrganizationId = CookieHandler.OrganizationId;
            var list = _connection.GetFieldSupervisorReport().Where(a => a.BranchId == BranchId && a.OrganizationId == OrganizationId).OrderByDescending(a => a.FieldSupervisorReportID).ToList();
            return View(list);
        }

        [HttpGet]
        public ActionResult Create(int id = 0)
        {
            BindDropDown();
            if (id > 0)
            {
                SSS.Repo.Model.FieldSupervisorReport obj = new SSS.Repo.Model.FieldSupervisorReport();
                obj = _connection.GetFieldSupervisorReport().Where(a => a.FieldSupervisorReportID == id).FirstOrDefault();
                obj.CreatedDate = Convert.ToDateTime(obj.CreatedDate);
                obj.GuardName = obj.Guards_ID + "-" + obj.GuardName;
                obj.SupervisorName = obj.Supervisor_Id + "-" + obj.SupervisorName;
                return View(obj);
            }
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(FieldSupervisorReport report, HttpPostedFileBase Image, HttpPostedFileBase G_Image)
        {
            BindDropDown();
            int guardID = 0;
            int loginUserId = 0;
            int branchId = 0;
            int organizationId = 0;

            var guardDetail = _connection.GetGuardDetailbyIds(report.Guards_ID);
            var supervisorDetail = _connection.GetGuardDetailbyIds(report.Supervisor_Id);
            if (guardDetail != null)
            {
                report.GuardName = guardDetail.GuardName;
            }
            if (supervisorDetail != null)
            {
                report.SupervisorName = supervisorDetail.GuardName;
            }
            //if (report.GuardName != null)
            //{
            //    string[] ext = report.GuardName.Split('-');
            //    report.Guards_ID = Convert.ToInt32(ext[0].ToString());
            //    report.GuardName = ext[1].ToString();
            //}
            //if (report.SupervisorName != null)
            //{
            //    string[] ext_SP = report.SupervisorName.Split('-');
            //    report.Supervisor_Id = Convert.ToInt32(ext_SP[0].ToString());
            //    report.SupervisorName = ext_SP[1].ToString();
            //}
            report.CreatedDate = DateTime.Now;

            if (Image != null)
            {
                report.SupervisorSignature = UploadImage(AppConstants.GuardPhoto, Image);
                //string uniqueFileName = AppConstants.GuardPhoto + "_" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                //report.SupervisorSignature = UploadImage(uniqueFileName, Image);
            }
            else
            {
                report.SupervisorSignature = Convert.ToString(TempData["imageTemp"]);
            }

            if (Image != null)
            {
                report.GuardSignature = UploadImage(AppConstants.GuardPhoto, G_Image);
            }
            else
            {
                report.GuardSignature = Convert.ToString(TempData["imageTemp"]);
            }
            // Handling the guard signature
            //if (Request.Form["signature_data"] != null)
            //{
            //    var signatureData = Request.Form["signature_data"];
            //    report.GuardSignature = SaveSignatureToFile(signatureData);
            //}
            //else
            //{
            //    report.GuardSignature = Convert.ToString(TempData["imageTemp"]);
            //}           
            loginUserId = Convert.ToInt32(CookieHandler.LoginUserId);
            branchId = CookieHandler.BranchId;

            organizationId = CookieHandler.OrganizationId;

            if (report.FieldSupervisorReportID > 0)
            {
                _connection.UpdateFieldSupervisorReport(report);
            }
            else
            {
                report.OrganizationId = organizationId;
                report.BranchId = branchId;
                _connection.InsertFieldSupervisorReport(report);
            }



            SystemNotification notification = new SystemNotification
            {
                AssignedToUserId = report.Guards_ID,
                CreatedByUserId = loginUserId,
                BranchID = branchId,
                OrganizationID = organizationId,
                CreateDateTime = DateTime.Now,
                NotificationType = "Report Submission Notification.",
                Message = "You have received a Field Supervisor Report."
            };
            _connection.InsertSystemNotification(notification);

            return RedirectToAction("Index");
        }

        private string SaveSignatureToFile(string signatureData)
        {
            string result = string.Empty;
            if (!string.IsNullOrEmpty(signatureData))
            {
                // Extract base64 string from dataURL
                var base64Data = signatureData.Substring(signatureData.IndexOf(',') + 1);
                byte[] imageBytes = Convert.FromBase64String(base64Data);

                var fileName = BusinessManager.GetRandomNumber(10) + ".png";
                var filePath = Path.Combine(Server.MapPath(AppConstants.GuardPhoto), fileName);
                System.IO.File.WriteAllBytes(filePath, imageBytes);
                result = fileName;
            }
            return result;
        }

        public string UploadImage(string path, HttpPostedFileBase image)
        {
            string result = string.Empty;
            if (path != string.Empty && image != null)
            {
                var fileName = BusinessManager.GetRandomNumber(10) + DateTime.Now.ToString("yyyyMMddHHmmssfff")+ image.FileName ;
                image.SaveAs(HttpContext.Server.MapPath(path) + fileName);
                result = fileName;
            }
            return result;
        }


        [HttpGet]
        public ActionResult GetFilteredReports(string fromDate, string toDate)
        {
            try
            {
                if (string.IsNullOrEmpty(fromDate) || string.IsNullOrEmpty(toDate))
                {
                    return Json(new { error = "Date parameters cannot be empty." }, JsonRequestBehavior.AllowGet);
                }

                DateTime parsedFromDate = DateTime.ParseExact(fromDate, "MM/dd/yyyy", CultureInfo.InvariantCulture);
                DateTime parsedToDate = DateTime.ParseExact(toDate, "MM/dd/yyyy", CultureInfo.InvariantCulture);

                int OrganizationId = CookieHandler.OrganizationId;
                int BranchID = CookieHandler.BranchId;

                var filteredReports = _connection.FieldSuperVisorReportFilter(
                    OrganizationId,
                    BranchID,
                    parsedFromDate,
                    parsedToDate
                );

                // Check if the filtered reports collection is empty
                if (!filteredReports.Any())
                {
                    return Json(new { message = "No data found."}, JsonRequestBehavior.AllowGet);
                }

                return View(filteredReports);
            }
            catch (FormatException ex)
            {
                return Json(new { error = "Invalid date format. Please use MM/dd/yyyy." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = "Error processing request: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }




        private void BindDropDown()
        {
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            List<sp_getSupervisorsByOrgandBranch> list = new List<sp_getSupervisorsByOrgandBranch>();
            list = _connection.sp_getSupervisorsByOrgandBranch(OrganizationID, BranchID, (int)EnumguardType.FieldSupervisors).ToList();
            var supervisors = new SelectList(list, "Guards_ID", "GuradName").ToList();
            ViewBag.supervisors = supervisors;

            List<sp_getSupervisorsByOrgandBranch> Glist = new List<sp_getSupervisorsByOrgandBranch>();
            Glist = _connection.sp_getSupervisorsByOrgandBranch(OrganizationID, BranchID, (int)EnumguardType.SecurityGuards).ToList();
            var Guradlist = new SelectList(Glist, "Guards_ID", "GuradName").ToList();
            ViewBag.Guradlist = Guradlist;

            //var clientScheduleDropdown = _connection.GetSP_ScheduleDropdown(BranchID, OrganizationID).ToList();
            //ViewBag.ClientScheduleListwithShift = new SelectList(clientScheduleDropdown, "DisplayId", "DispalyTitle");



            var clientScheduleDropdownV1 = _connection.GetSP_ScheduleDropdown(BranchID, OrganizationID).ToList();
            ViewBag.ClientScheduleListwithShiftlist = new SelectList(clientScheduleDropdownV1, "DispalyTitle", "DispalyTitle");
        }
    }
}
