using SSS.Common;
using SSS.Common.DTO;
using SSS.EF;
using SSS.Repo;
using SSS.Repo.AdminDTO;
using SSS.Repository.Implementation;
using SSS.WebUI.Security;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageReportsController : Controller
    {
        private readonly UnitOfWork _uow = new UnitOfWork();
        MyRepository _connection = new MyRepository();
        // GET: ManageReports
        public ActionResult TrailBalance()
        {
            ReportDTO dto = new ReportDTO();
            dto.FromDate = BusinessManager.DateTimeNow().ToString(BusinessManager.GenralDateForamt());
            dto.ToDate = BusinessManager.DateTimeNow().ToString(BusinessManager.GenralDateForamt());

            return View(dto);
        }
        [HttpPost]
        public ActionResult LoadTrailBalance(ReportDTO dto)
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
            var bal = _uow.TrailBalanceListRepository.GetFromProc("TrailBalanceList " + OrganizationID + "," + BranchID + ",'" + dto.FromDate + "','" + dto.ToDate + "'");
            return View(bal);
        }
        public ActionResult StockReport()
        {
            StockReportDTO dto = new StockReportDTO();
            dto.FromDate = BusinessManager.DateTimeNow().ToString(BusinessManager.GenralDateForamt());
            dto.ToDate = BusinessManager.DateTimeNow().ToString(BusinessManager.GenralDateForamt());
            dto.IsAssign = false;
            BindDropDown();
            return View(dto);
        }
        [HttpPost]
        public ActionResult LoadStockReport(StockReportDTO dto)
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
            if (dto.VendorID == null)
            {
                dto.VendorID = 0;
            }
            if (dto.FromLocation == null)
            {
                dto.FromLocation = 0;
            }
            if (dto.ToLocation == null)
            {
                dto.ToLocation = 0;
            }
            if (dto.ItemID == null)
            {
                dto.ItemID = 0;
            }
            if (dto.StockTypeID == null)
            {
                dto.StockTypeID = 0;
            }

            var bal = _uow.StockReportListRepository.GetFromProc("StockReportList " + "'" + dto.FromDate + "','" + dto.ToDate + "'," + dto.VendorID + "," + dto.ItemID + "," + dto.StockTypeID + "," + OrganizationID + "," + BranchID + "," + dto.FromLocation + "," + dto.ToLocation + "," + dto.IsAssign);
            return View(bal);
        }
        public ActionResult GuardClientScheduleDetail()
        {
            BindDropDown();
            ReportDTO dto = new ReportDTO();
            dto.FromDate = BusinessManager.DateTimeNow().ToString(BusinessManager.GenralDateForamt());
            dto.ToDate = BusinessManager.DateTimeNow().AddMonths(1).ToString(BusinessManager.GenralDateForamt());
            return View(dto);
        }
        [HttpPost]
        public ActionResult LoadGuardClientScheduleDetail(ReportDTO dto)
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
            var detail = _uow.ScheduleDetailGuardAndClientRepository.GetFromProc("ScheduleDetailGuardAndClient " + OrganizationID + "," + BranchID + ",'" + dto.FromDate + "','" + dto.ToDate + "'");
            return View(detail);
        }
        public ActionResult ReplacementReport()
        {
            ReportDTO dto = new ReportDTO();
            dto.FromDate = BusinessManager.DateTimeNow().ToString(BusinessManager.GenralDateForamt());
            dto.ToDate = BusinessManager.DateTimeNow().ToString(BusinessManager.GenralDateForamt());
            BindDropDown();
            return View(dto);
        }
        [HttpPost]
        public ActionResult LoadReplacementReport(ReportDTO dto)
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
            var bal = _uow.ReplacementListRepository.GetFromProc("ReplacementList " + "'" + dto.FromDate + "','" + dto.ToDate + "'," + OrganizationID + "," + BranchID + "," + dto.ShiftTypeId);
            return View(bal);
        }

        public ActionResult OvertimeReport()
        {
            ReportDTO dto = new ReportDTO();
            dto.FromDate = BusinessManager.DateTimeNow().ToString(BusinessManager.GenralDateForamt());
            dto.ToDate = BusinessManager.DateTimeNow().ToString(BusinessManager.GenralDateForamt());
            BindDropDown();
            return View(dto);
        }
        [HttpPost]
        public ActionResult LoadOvertimeReport(ReportDTO dto)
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
            var bal = _uow.OvertimeListRepository.GetFromProc("OvertimeList " + "'" + dto.FromDate + "','" + dto.ToDate + "'," + OrganizationID + "," + BranchID + "," + dto.ShiftTypeId);
            return View(bal);
        }

        public ActionResult ScheduleGuardReport()
        {
            ReportDTO dto = new ReportDTO();
            dto.FromDate = BusinessManager.DateTimeNow().ToString(BusinessManager.GenralDateForamt());
            dto.ToDate = BusinessManager.DateTimeNow().AddMonths(1).ToString(BusinessManager.GenralDateForamt());
            BindDropDown();
            return View(dto);
        }
        [HttpPost]
        public ActionResult LoadScheduleGuardReport(ReportDTO dto)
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
            var bal = _uow.ScheduleGuardReportRepository.GetFromProc("ScheduleGuardReport " + OrganizationID + "," + BranchID + ",'" + dto.FromDate + "','" + dto.ToDate + "'");
            return View(bal);
        }
        public ActionResult UnScheduleGuardReport()
        {
            ReportDTO dto = new ReportDTO();
            dto.FromDate = BusinessManager.DateTimeNow().ToString(BusinessManager.GenralDateForamt());
            dto.ToDate = BusinessManager.DateTimeNow().AddMonths(1).ToString(BusinessManager.GenralDateForamt());
            BindDropDown();
            return View(dto);
        }
        [HttpPost]
        public ActionResult LoadUnScheduleGuardReport(ReportDTO dto)
        {
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            // var bal = _uow.UnScheduleGuardReportRepository.GetFromProc("UnScheduleGuardReport " + OrganizationID + "," + BranchID + ",'" + dto.FromDate + "','" + dto.ToDate + "'");
            DateTime fromDate = Convert.ToDateTime(dto.FromDate);
            DateTime toDate = Convert.ToDateTime(dto.ToDate);
            var bal = _connection.GetUnScheduleGuardReport(OrganizationID,BranchID,fromDate,toDate);
            if(bal.Count == 0)
            {
                ViewBag.ErrorMessage = "No unscheduled guards found for the selected dates. Either all guards are scheduled, or no scheduling data exists for this range. Please try different dates.";
            }
            return View(bal);
        }


        public ActionResult ProfitLossReport()
        {
            ReportDTO dto = new ReportDTO();
            dto.FromDate = BusinessManager.DateTimeNow().ToString(BusinessManager.SearchDatePickerFormat());
            dto.ToDate = BusinessManager.DateTimeNow().ToString(BusinessManager.SearchDatePickerFormat());
            dto.ShiftTypeId = -1;
            return View(dto);
        }
        [HttpPost]
        public ActionResult LoadProfitLossReport(ReportDTO dto)
        {
            List<ProfitLossDTO> list = new List<ProfitLossDTO>();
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
            list = _connection.GetProfitLoss(BranchID, OrganizationID, dto.FromDate, dto.ToDate);

            return View(list);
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
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            var vendor = _uow.VendorDropDownRepository.GetFromProc("VendorDropDown " + OrganizationID + "," + BranchID).ToList();
            List<SelectListItem> vendorList = new SelectList(vendor, "Vendor_ID", "VendorName").ToList();
            ViewBag.Vendors = vendorList;
            var type = _uow.StockTypeRepository.Get();
            List<SelectListItem> typeList = new SelectList(type, "StockType_ID", "StockTypeTitle").ToList();
            ViewBag.StockTypes = typeList;
            var item = _uow.ItemRepository.Get();
            List<SelectListItem> itemList = new SelectList(item, "Item_ID", "ItemName").ToList();
            ViewBag.Items = itemList;
            var shiftTypeAll = _uow.ShiftTypeRepository.Get();
            List<SelectListItem> shiftTypeListAll = new SelectList(shiftTypeAll, "ShiftType_ID", "Title").ToList();
            ViewBag.ShiftTypesAll = shiftTypeListAll;
            var branche = _uow.UsersProfileBranchesDropDownRepository.GetFromProc("UsersProfileBranchesDropDown " + OrganizationID).ToList();
            List<SelectListItem> branchesList = new SelectList(branche, "UsersProfile_ID", "UserName").ToList();
            ViewBag.Branches = branchesList;

            var ClientShiftDropdown = _connection.GetSP_ScheduleDropdown(BranchID, OrganizationID);
            ViewBag.ClientLocationShiftDropdown = new SelectList(ClientShiftDropdown, "DisplayId", "DispalyTitle");
        }
    }
}