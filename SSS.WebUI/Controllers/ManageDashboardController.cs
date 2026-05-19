using Microsoft.Ajax.Utilities;
using SSS.Common;
using SSS.Repo;
using SSS.Repo.AdminDTO;
using SSS.Repo.Model;
using SSS.Repository.Implementation;
using SSS.WebUI.Security;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]

    public class ManageDashboardController : Controller
    {
        private readonly UnitOfWork _uow = new UnitOfWork();
        private AttendanceMasterDetailRepository _GuardsRepo = new AttendanceMasterDetailRepository();
        MyRepository _connection = new MyRepository();
        // GET: ManageDashboard
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult FieldSupervisors()
        {
            return View();
        }

        public ActionResult ShiftSupervisors()
        {
            return View();
        }

        public ActionResult SecurityGuards()
        {
            List<ScheduleDetailGuardAndClientDTO> schedualList = new List<ScheduleDetailGuardAndClientDTO>();
            //long Guards_ID = 0;
            //long UserProfile_Id = 0;
            //int OrganizationID = 0;
            //int BranchID = 0;
            //int UserTypeId = 0;

            string GuardName = string.Empty;
            //if (Session[SessionKeyItems.LoginUserID] != null)
            //{
            //    Guards_ID = Convert.ToInt32(Session[SessionKeyItems.Guards_ID]);
            //}
            //if (Session[SessionKeyItems.LoginUserID] != null)
            //{
            //    UserProfile_Id = Convert.ToInt32(Session[SessionKeyItems.LoginUserID]);
            //}
            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    OrganizationID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    BranchID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}
            //if (Session[SessionKeyItems.GuardsTypeID] != null)
            //{
            //    UserTypeId = Convert.ToInt32(Session[SessionKeyItems.GuardsTypeID]);
            //}

            long Guards_ID = CookieHandler.Guards_ID;
            long UserProfile_Id = CookieHandler.LoginUserId;
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            int UserTypeId = CookieHandler.LoginUserTypeID;

            if (Guards_ID > 0)
            {
                var a = _connection.GetGuardNameById(Guards_ID);
                GuardName = a.GuardName;
            }

            ViewBag.GuardName = GuardName;


            schedualList = _GuardsRepo.GetScheduleDetailGuardAndClient(OrganizationID, BranchID, Guards_ID, UserProfile_Id, UserTypeId);

            schedualList = schedualList.DistinctBy(w => w.GuardShift).ToList();// it was showing duplicate rcords
            return View(schedualList);
        }



        public ActionResult Dispatchers()
        {
            return View();
        }

        public ActionResult ScheduleGuards()
        {
            DashboardContractedViewModelNEW model = new DashboardContractedViewModelNEW();
            var now = BusinessManager.DateTimeNow();
            DateTime dateFrom = new DateTime(now.Year, now.Month, 1);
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

            //  var count = _uow.ScheduleGuardsCountRepository.GetFromProc("ScheduleGuardsCount " +"'"+dateFrom+"','"+ now + "',"+ OrganizationID + "," + BranchID).FirstOrDefault();
            //   model.schCount = count;
            using (MyRepository mr = new MyRepository())
            {
                model.ClientShiftWithLocation = mr.GetClientShiftsWithLocation(OrganizationID, BranchID, dateFrom, now).ToList();
            }
            model.FromDate = dateFrom.ToString(BusinessManager.GenralDateForamt());
            model.ToDate = now.ToString(BusinessManager.GenralDateForamt());



            return View(model);
        }
        [HttpPost]
        public ActionResult GetScheduleGuards(DateTime dateFrom, DateTime dateTo)
        {
            DashboardContractedViewModelNEW model = new DashboardContractedViewModelNEW();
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
            //    var count = _uow.ScheduleGuardsCountRepository.GetFromProc("ScheduleGuardsCount " + "'" + dateFrom + "','" + dateTo + "'," + OrganizationID + "," + BranchID).FirstOrDefault();
            //model.schCount = count;
            model.FromDate = dateFrom.ToString(BusinessManager.GenralDateForamt());
            model.ToDate = dateTo.ToString(BusinessManager.GenralDateForamt());
            using (MyRepository mr = new MyRepository())
            {
                model.ClientShiftWithLocation = mr.GetClientShiftsWithLocation(OrganizationID, BranchID, dateFrom, dateTo).ToList();
            }
            model.FromDate = dateFrom.ToString(BusinessManager.GenralDateForamt());
            // model.ToDate = dateTo

            return View(model);

        }

        public ActionResult ContractedGuards()
        {

            //   List<SSS.Repo.Model.ShiftContractDto> dl = new List<Repo.Model.ShiftContractDto>();


            DashboardContractedViewModelNEW model = new DashboardContractedViewModelNEW();
            var now = BusinessManager.DateTimeNow();
            DateTime dateFrom = new DateTime(now.Year, now.Month, 1);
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
            //  var count = _uow.ContractedGuardsCountRepository.GetFromProc("ContractedGuardsCount " + "'" + dateFrom + "','" + now + "'," + OrganizationID + "," + BranchID).FirstOrDefault();
            //  model.conCount = count;

            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;

            model.FromDate = dateFrom.ToString(BusinessManager.GenralDateForamt());
            model.ToDate = now.ToString(BusinessManager.GenralDateForamt());

            using (MyRepository re = new MyRepository())
            {
                model.ShiftContractDto = re.GetShiftContracts(dateFrom, now, OrganizationID, BranchID).ToList();
            }

            return View(model);
        }
        [HttpPost]
        public ActionResult GetContractedGuards(DateTime dateFrom, DateTime dateTo)
        {
            DashboardContractedViewModelNEW model = new DashboardContractedViewModelNEW();
            var now = BusinessManager.DateTimeNow();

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
            var count = _uow.ContractedGuardsCountRepository.GetFromProc("ContractedGuardsCount " + "'" + dateFrom + "','" + dateTo + "'," + OrganizationID + "," + BranchID).FirstOrDefault();
            //  model.conCount = count;
            model.FromDate = dateFrom.ToString(BusinessManager.GenralDateForamt());
            model.ToDate = dateTo.ToString(BusinessManager.GenralDateForamt());

            using (MyRepository re = new MyRepository())
            {
                model.ShiftContractDto = re.GetShiftContracts(dateFrom, now, OrganizationID, BranchID).ToList();
            }

            return View(model);
        }
        public ActionResult StockItemReport()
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
            var stock = _uow.StockReportItemsRepository.GetFromProc("StockReportItems " + OrganizationID + "," + BranchID);
            return View(stock);
        }
        public ActionResult GuardsOnDuty()
        {
            DashboardContractedViewModelNEW model = new DashboardContractedViewModelNEW();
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
            var date = BusinessManager.DateTimeNow();

            //   var stock = _uow.GuardsOnDutyRepository.GetFromProc("GuardsOnDuty " + OrganizationID + "," + BranchID+",'"+date+"'").FirstOrDefault();
            //  model.schCount = stock;
            using (MyRepository r = new MyRepository())
            {
                //  model.GuardsOnDutyDto = r.GetGuardsOnDuty(OrganizationID, BranchID, date);
                model.GuardsOnDutyDtoList = r.PersonIntheSystem(BranchID).ToList();
            }
            model.SelectedDateString = date.ToShortDateString();
            return View(model);
        }
        [HttpPost]
        public ActionResult GetGuardsOnDuty(DateTime dateTo)
        {
            DashboardContractedViewModelNEW model = new DashboardContractedViewModelNEW();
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
            //  var date = BusinessManager.DateTimeNow();

            //   var stock = _uow.GuardsOnDutyRepository.GetFromProc("GuardsOnDuty " + OrganizationID + "," + BranchID + ",'" + date + "'").FirstOrDefault();
            //  model.schCount = stock;
            using (MyRepository r = new MyRepository())
            {
                model.GuardsOnDutyDto = r.GetGuardsOnDuty(OrganizationID, BranchID, dateTo);
            }
            model.SelectedDate = dateTo;
            return View(model);
        }
        public ActionResult TodayAttendance(DateTime dateTo)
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
            var att = _uow.TodayAttendanceDetailRepository.GetFromProc("TodayAttendanceDetail " + OrganizationID + "," + BranchID + ",'" + dateTo + "'").ToList();
            return View(att);
        }
        public ActionResult WebInquiry()
         {
            var list = _connection.GetWebInquiriesList().OrderByDescending(a => a.InquiryID).Take(5).ToList();
            return View(list);
        }

        [HttpPost]
        public ActionResult DeleteInquiry(List<int> id)
        {
            if (id != null && id.Count > 0)
            {
                foreach (var inquiryId in id)
                {
                    _connection.DeleteWebInquiry(inquiryId);
                }
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult DeleteQuotes(List<int> id)
        {
            if (id != null && id.Count > 0)
            {
                foreach (var quoteid in id)
                {
                    _connection.DeleteQuotations(quoteid);
                }
                return Json(new { success = true });
            }

            return Json(new { success = false });
        }


        public ActionResult QuotesRequest()
        {
            var list = _connection.SP_GetQuotationsLists().OrderByDescending(a => a.QuoteId).Take(5).ToList();
            return View(list);
        }
        public ActionResult Notification()
        {
            //int guardId = 0;
            //if (Session[SessionKeyItems.Guards_ID] != null)
            //{
            //    guardId = Convert.ToInt32(Session[SessionKeyItems.Guards_ID]);
            //}
            //int guardId = CookieHandler.Guards_ID;
            int guardId = Convert.ToInt32(CookieHandler.LoginUserId);
            var NotifiLst = _connection.GetSystemNotificationWithName(guardId).OrderByDescending(a => a.CreateDateTime).ToList();
            if (guardId > 0)
            {
                ViewBag.TotalNotification = NotifiLst.Count();
                return View(NotifiLst);
            }
            else
            {
                return View(NotifiLst);
            }

        }
        public ActionResult SystemMessages()
        {
            //int GuardId = 0;
            //if (Session[SessionKeyItems.Guards_ID] != null)
            //{
            //    GuardId = Convert.ToInt32(Session[SessionKeyItems.Guards_ID]);
            //}

            int GuardId = CookieHandler.Guards_ID;
            long ClientID = CookieHandler.ClientId;
            if (ClientID > 0)
            {
                var newclientmessages = _connection.GetSystemMessagesWithNameV2(ClientID).ToList();
                return View(newclientmessages);
            }
            var MessLst = _connection.GetSystemMessagesWithName(GuardId).Where(a => a.Clients_ID == 0).ToList();
            return View(MessLst);

            //int Guards_ID = CookieHandler.Guards_ID;
            //long ClientID = CookieHandler.ClientId;
            //if (ClientID > 0)
            //{
            //    var newclientmessages = _connection.MySystemAlertsforclients(ClientID).Where(a => a.Clients_ID != 0).ToList();
            //    return View(newclientmessages);
            //}
            //var list = _connection.MySystemAlerts(Guards_ID).Where(a => a.Clients_ID == 0).ToList();
            //return View(list);
        }


        public ActionResult ScheduleDetailList()
        {
            //int userTypeId = 0;
            //int orgId = 0;
            //int branchId = 0;

            //if (Session[SessionKeyItems.LoginUserTypeID] != null)
            //{
            //    userTypeId = Convert.ToInt32(Session[SessionKeyItems.LoginUserTypeID]);
            //}

            //if (userTypeId == 2) // Organization
            //{
            //    if (Session[SessionKeyItems.OrganizationID] != null)
            //    {
            //        orgId = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //    }
            //}
            //else if (userTypeId == 3) // Branch
            //{
            //    if (Session[SessionKeyItems.OrganizationID] != null)
            //    {
            //        orgId = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //    }
            //    if (Session[SessionKeyItems.BranchID] != null)
            //    {
            //        branchId = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //    }
            //}

            int userTypeId = CookieHandler.LoginUserTypeID;
            int orgId = 0;
            int branchId = 0;



            if (userTypeId == 2) // Organization
            {

                orgId = CookieHandler.OrganizationId;

            }
            else if (userTypeId == 3) // Branch
            {
                orgId = CookieHandler.OrganizationId;
                branchId = CookieHandler.BranchId;
            }
            var list = _connection.GetScheduleDetailLists(userTypeId, orgId, branchId).ToList();
            return View(list);
        }
    }
}