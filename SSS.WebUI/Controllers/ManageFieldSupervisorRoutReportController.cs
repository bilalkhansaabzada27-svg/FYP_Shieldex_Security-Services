using SSS.Common;
using SSS.Common.DTO;
using SSS.Repo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SSS.WebUI.Security;
namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageFieldSupervisorRoutReportController : Controller
    {
        // GET: ManageFieldSupervisorRoutReport
        MyRepository _connection = new MyRepository();

        public ActionResult FieldSupervisorRoutReport()
        {
           
            return View();
        }

        public ActionResult LoadAttendanceReport(AttendanceReportDTO dto)
        {
            
            //int Guards_ID = 0;
            if (CookieHandler.Guards_ID > 0 && CookieHandler.GuardsTypeID == (int)EnumguardType.SecurityGuards)
            {
                //Guards_ID = Convert.ToInt32(Session[SessionKeyItems.Guards_ID]);
                // var report_gd = _uow.AttendanceReportRepository.GetFromProc("AttendanceReport '" + dto.FromDate + "','" + dto.ToDate + "'," + dto.ShiftiTypeID + "," + dto.AssignmentTypeID + "," + OrganizationID + "," + BranchID).Where(a => a.Guards_ID == Guards_ID).ToList();
                var report_gd = _connection.GetFieldSupervisorRoutReports(dto.FromDate, dto.ToDate);
                var listForSession_gd = _connection.GetFieldSupervisorRoutReports(Convert.ToDateTime(dto.FromDate), Convert.ToDateTime(dto.ToDate)).ToList();
                Session["sss"] = listForSession_gd;
                return View(report_gd);
            }

          //  var report = _uow.AttendanceReportRepository.GetFromProc("AttendanceReport '" + dto.FromDate + "','" + dto.ToDate + "'," + dto.ShiftiTypeID + "," + dto.AssignmentTypeID + "," + OrganizationID + "," + BranchID).ToList();
            var report = _connection.GetFieldSupervisorRoutReports(dto.FromDate, dto.ToDate);
            var listForSession = _connection.GetFieldSupervisorRoutReports(Convert.ToDateTime(dto.FromDate), Convert.ToDateTime(dto.ToDate)).ToList();
            Session["sss"] = listForSession;

            return View(report);
        }
    }
}