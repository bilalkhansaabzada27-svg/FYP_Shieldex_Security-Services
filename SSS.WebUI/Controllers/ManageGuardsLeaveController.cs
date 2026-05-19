using SSS.EF;
using SSS.Repository.Implementation;
using SSS.WebUI.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SSS.Common.DTO;
using SSS.Common;
using SSS.Repo;
using SSS.Repo.AdminDTO;
using System.Globalization;
using SSS.Repo.Model;
using Microsoft.Ajax.Utilities;

namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]    
    public class ManageGuardsLeaveController : Controller
    {
        int Guards_ID = 0;
        private readonly UnitOfWork _uow = new UnitOfWork();
        private AttendanceMasterDetailRepository _GuardsRepo = new AttendanceMasterDetailRepository();
        MyRepository _connection = new MyRepository();
        // GET: ManageGuardLeaves
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult FuneralLeave(int id=0)
        {
            GuardLeaveV1DTO dto = new GuardLeaveV1DTO();
            dto.FromDate = BusinessManager.DateTimeNow().AddDays(1).ToString(BusinessManager.GenralDateForamt());
            dto.ToDate = BusinessManager.DateTimeNow().AddDays(2).ToString(BusinessManager.GenralDateForamt());
            BindDropDown();


            //Add Edit Logics Here
            long Guards_ID = CookieHandler.Guards_ID;
            dto.Guards_ID = Guards_ID;
            return View(dto);
        }
        [HttpPost]
        public string FuneralLeave(GuardLeaveV1DTO dto, HttpPostedFileBase G_Image)
        {
            string result = string.Empty;
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            long LoginUserID = Convert.ToInt32(CookieHandler.LoginUserId);
            int Guards_ID = Convert.ToInt32(CookieHandler.Guards_ID);

            int clientLocationId = 0;
            int clientLocationShiftTypeID = 0;
            int clientID = 0;
            if (Guards_ID > 0)
            {
                var guardShiftLocationLookup = _connection.GetGuardShiftLocationLookup(Guards_ID, BranchID);
                var clientIdforsplit = guardShiftLocationLookup.FirstOrDefault();
                if (clientIdforsplit != null)
                {
                    string[] l2 = clientIdforsplit.DisplayId.Split('-');
                    clientID = Convert.ToInt32(l2[0].ToString());
                    clientLocationShiftTypeID = Convert.ToInt32(l2[1].ToString());
                    clientLocationId = Convert.ToInt32(l2[2].ToString());
                    dto.ClientLocation_ID = clientLocationId;
                    dto.ClinetID = clientID;
                    dto.ClientLocation_ShfitId = clientLocationShiftTypeID;
                }
            }
            else
            {
                var guardShiftLocationLookup = _connection.GetSP_ScheduleDropdown(BranchID, OrganizationID);
                var clientIdforsplit = guardShiftLocationLookup.FirstOrDefault();
                if (clientIdforsplit != null)
                {
                    string[] l2 = clientIdforsplit.DisplayId.Split('-');
                    clientID = Convert.ToInt32(l2[0].ToString());
                    clientLocationShiftTypeID = Convert.ToInt32(l2[1].ToString());
                    clientLocationId = Convert.ToInt32(l2[2].ToString());
                    dto.ClinetID = clientID;
                    dto.ClientLocation_ID = clientLocationId;
                    dto.ClientLocation_ShfitId = clientLocationShiftTypeID;
                }
            }

            dto.leave_type_id = 3; // 3 represent Funeral Leaves
            dto.LeaveStatusId = 1; // 1 as pending
            dto.CreatedDate = DateTime.Now;
            var guard = _GuardsRepo.GetGuardByUsersProfileId(dto.Guards_ID);

            // Define the dates
            DateTime fromDate = Convert.ToDateTime(dto.FromDate);
            DateTime toDate = Convert.ToDateTime(dto.ToDate);

            // Calculate the difference
            TimeSpan dateDifference = toDate.Subtract(fromDate);

            // Get the number of days
            int numberOfDays = dateDifference.Days + 1;

            if (guard != null && guard.FuneralLeaveBalance >= numberOfDays)
            {
                _GuardsRepo.UpdateGuardLeaveBalance(guard.Guards_ID, dto.leave_type_id.ToString(), numberOfDays);
            }

            if (G_Image != null)
            {
                dto.GuardSignature = UploadImage(AppConstants.GuardPhoto, G_Image);
            }          

            try
            {
                if (dto.GuardsLeave_ID > 0)
                {
                    // _GuardsRepo.UpdateGuardsLeave(guardsLeave);
                    _connection.UpdateGuardsLeave(dto);
                }
                else
                {
                    dto.CreatedBy = LoginUserID;
                    dto.Branch_ID = BranchID;
                    dto.Organization_ID = OrganizationID;
                    var model = _connection.InsertGuardsLeave(dto);
                    return model.ToString();
                }
            }
            catch (Exception ex)
            {
                result = ex.ToString();
            }
            return string.Empty;
        }

        public ActionResult SickLeave(int id = 0)
        {
            GuardLeaveV1DTO dto = new GuardLeaveV1DTO();
            dto.FromDate = BusinessManager.DateTimeNow().AddDays(1).ToString(BusinessManager.GenralDateForamt());
            dto.ToDate = BusinessManager.DateTimeNow().AddDays(2).ToString(BusinessManager.GenralDateForamt());
            BindDropDown();


            //Add Edit Logics Here

            long Guards_ID = 0;
            if (CookieHandler.Guards_ID>0)
            {
                Guards_ID = CookieHandler.Guards_ID;
                dto.Guards_ID = Guards_ID;
            }
            return View(dto);
        }
        [HttpPost]
        public string SickLeave(GuardLeaveV1DTO dto, HttpPostedFileBase G_Image)
        {
            string result = string.Empty;
            long LoginUserID = CookieHandler.LoginUserId;
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            int Guards_ID = CookieHandler.Guards_ID;

           
            int clientLocationId = 0;
            int clientLocationShiftTypeID = 0;
            int clientID = 0;
            if (Guards_ID > 0)
            {
                var guardShiftLocationLookup = _connection.GetGuardShiftLocationLookup(Guards_ID, BranchID);
                var clientIdforsplit = guardShiftLocationLookup.FirstOrDefault();
                if (clientIdforsplit != null)
                {
                    string[] l2 = clientIdforsplit.DisplayId.Split('-');
                    clientID = Convert.ToInt32(l2[0].ToString());
                    clientLocationShiftTypeID = Convert.ToInt32(l2[1].ToString());
                    clientLocationId = Convert.ToInt32(l2[2].ToString());
                    dto.ClientLocation_ID = clientLocationId;
                    dto.ClinetID = clientID;
                    dto.ClientLocation_ShfitId = clientLocationShiftTypeID;
                }
            }
            else
            {
                var guardShiftLocationLookup = _connection.GetSP_ScheduleDropdown(BranchID, OrganizationID);
                var clientIdforsplit = guardShiftLocationLookup.FirstOrDefault();
                if (clientIdforsplit != null)
                {
                    string[] l2 = clientIdforsplit.DisplayId.Split('-');
                    clientID = Convert.ToInt32(l2[0].ToString());
                    clientLocationShiftTypeID = Convert.ToInt32(l2[1].ToString());
                    clientLocationId = Convert.ToInt32(l2[2].ToString());
                    dto.ClinetID = clientID;
                    dto.ClientLocation_ID = clientLocationId;
                    dto.ClientLocation_ShfitId = clientLocationShiftTypeID;
                }
            }

            dto.leave_type_id = 2; // 2 represent Sick Leaves
            dto.LeaveStatusId = 1; // 1 as pending
            dto.CreatedDate = DateTime.Now;
            var guard = _GuardsRepo.GetGuardByUsersProfileId(dto.Guards_ID);

            // Define the dates
            DateTime fromDate = Convert.ToDateTime(dto.FromDate);
            DateTime toDate = Convert.ToDateTime(dto.ToDate);

            // Calculate the difference
            TimeSpan dateDifference = toDate.Subtract(fromDate);

            // Get the number of days
            int numberOfDays = dateDifference.Days + 1;

            if (guard != null && guard.SickLeaveBalance >= numberOfDays)
            {
                _GuardsRepo.UpdateGuardLeaveBalance(guard.Guards_ID, dto.leave_type_id.ToString(), numberOfDays);
            }

            if (G_Image != null)
            {
                dto.GuardSignature = UploadImage(AppConstants.GuardPhoto, G_Image);
            }

            try
            {
                if (dto.GuardsLeave_ID > 0)
                {
                    // _GuardsRepo.UpdateGuardsLeave(guardsLeave);
                    _connection.UpdateGuardsLeave(dto);
                }
                else
                {
                    dto.CreatedBy = LoginUserID;
                    dto.Branch_ID = BranchID;
                    dto.Organization_ID = OrganizationID;
                    var model = _connection.InsertGuardsLeave(dto);
                    return model.ToString();
                }
            }
            catch (Exception ex)
            {
                result = ex.ToString();
            }
            return string.Empty;
        }

        public ActionResult Bind()
        {
            // New working for only logged in guard leave in grid
            List<GuardLeaveDTO> leavesList = new List<GuardLeaveDTO>();
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            int loginUserId = Convert.ToInt32(CookieHandler.LoginUserId);
            int guardId = Convert.ToInt32(CookieHandler.Guards_ID);
            //var guard = _GuardsRepo.GetGuardByUsersProfileId(loginUserId);
            if (guardId > 0)
            {
                leavesList = _GuardsRepo.GetGuardBookedLeaves(OrganizationID, BranchID, loginUserId);
                return View(leavesList);
            }
            else
            {
                leavesList = _connection.GetGuardLeaveforLocation(OrganizationID, BranchID);
                return View(leavesList);
            }
            
        }
        //Create Leave
        public ActionResult Crud(int id=0)
        {
            //  GuardLeaveDTO dto = new GuardLeaveDTO();
            GuardLeaveV1DTO dto = new GuardLeaveV1DTO();
            dto.FromDate = BusinessManager.DateTimeNow().AddDays(1).ToString(BusinessManager.GenralDateForamt());
            dto.ToDate = BusinessManager.DateTimeNow().AddDays(2).ToString(BusinessManager.GenralDateForamt());
            if (id > 0)
            {
                //var model = _uow.GuardsLeaveRepository.GetByID(id);
                var model = _GuardsRepo.GetGuardsLeaveById(id);
                dto.Branch_ID = model.Branch_ID;
                dto.CreatedBy = model.CreatedBy;
                dto.CreatedDate = model.CreatedDate;
                dto.FromDate = Convert.ToDateTime(model.FromDate).ToString(BusinessManager.GenralDateForamt());
                dto.ToDate = Convert.ToDateTime(model.ToDate).ToString(BusinessManager.GenralDateForamt());
                dto.GuardsLeave_ID = model.GuardsLeave_ID;
                dto.Guards_ID = model.Guards_ID;
                dto.Organization_ID = model.Organization_ID;
                dto.ReasonOfLeave = model.ReasonOfLeave; 
                dto.ClientLocation_ShfitId = model.ShiftType_ID;
                dto.ClinetID = Convert.ToInt32(model.ClinetID);
                dto.leave_type_id = model.leave_type_id;
                //var list = _uow.GuardScheduleDetailGuardLeaveRepository.GetFromProc("GuardScheduleDetailGuardLeave " + model.Guards_ID + ",'" + model.FromDate + "','" + model.ToDate + "'").FirstOrDefault();
                var list = _connection.GetGuardScheduleDetailGuardLeave(Convert.ToInt32(model.Guards_ID)).FirstOrDefault();
                dto.Client = list.Client;
                dto.Shift = list.Shifts;
            }
            BindDropDown();
           
            long Guards_ID = CookieHandler.Guards_ID;
            dto.Guards_ID = Guards_ID;
            return View(dto);
        }
        [HttpPost]
        public string Crud(GuardLeaveV1DTO dto)
        {
            string result = string.Empty;
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            int LoginUserID = Convert.ToInt32(CookieHandler.LoginUserId);
            int Guards_ID = Convert.ToInt32(CookieHandler.Guards_ID);

            int clientLocationId = 0;
            int clientLocationShiftTypeID = 0;
            int clientID = 0;
            if (Guards_ID > 0)
            {
                var guardShiftLocationLookup = _connection.GetGuardShiftLocationLookup(Guards_ID, BranchID);
                var clientIdforsplit = guardShiftLocationLookup.FirstOrDefault();
                if (clientIdforsplit != null)
                {
                    string[] l2 = clientIdforsplit.DisplayId.Split('-');
                    clientID = Convert.ToInt32(l2[0].ToString());
                    clientLocationShiftTypeID = Convert.ToInt32(l2[1].ToString());
                    clientLocationId = Convert.ToInt32(l2[2].ToString());
                    dto.ClinetID = clientID;
                    dto.ClientLocation_ID = clientLocationId;
                    dto.ClientLocation_ShfitId = clientLocationShiftTypeID;
                }
            }
            else
            {
                var guardShiftLocationLookup = _connection.GetSP_ScheduleDropdown(BranchID, OrganizationID);
                var clientIdforsplit = guardShiftLocationLookup.FirstOrDefault();
                if (clientIdforsplit != null)
                {
                    string[] l2 = clientIdforsplit.DisplayId.Split('-');
                    clientID = Convert.ToInt32(l2[0].ToString());
                    clientLocationShiftTypeID = Convert.ToInt32(l2[1].ToString());
                    clientLocationId = Convert.ToInt32(l2[2].ToString());
                    dto.ClientLocation_ID = clientLocationId;
                    dto.ClinetID = clientID;
                    dto.ClientLocation_ShfitId = clientLocationShiftTypeID;
                }
            }


            var guard = _GuardsRepo.GetGuardByUsersProfileId(dto.Guards_ID);

            // Define the dates
            DateTime fromDate = Convert.ToDateTime(dto.FromDate);
            DateTime toDate = Convert.ToDateTime(dto.ToDate);

            // Calculate the difference
            TimeSpan dateDifference = toDate.Subtract(fromDate);

            // Get the number of days
            int numberOfDays = dateDifference.Days + 1;

            
                if (guard != null && guard.AnnualLeaveBalance >= numberOfDays)
                {
                    _GuardsRepo.UpdateGuardLeaveBalance(guard.Guards_ID, dto.leave_type_id.ToString(), numberOfDays);
                }


            dto.leave_type_id = 1; // 1 represent Annual Leave
            dto.LeaveStatusId = 1; // 1 as pending
            dto.CreatedDate = DateTime.Now;
            try
            {
                if (dto.GuardsLeave_ID > 0)
                {
                    // _GuardsRepo.UpdateGuardsLeave(guardsLeave);
                    _connection.UpdateGuardsLeave(dto);
                }
                else
                {
                    dto.CreatedBy = LoginUserID;
                    dto.Branch_ID = BranchID;
                    dto.Organization_ID = OrganizationID;
                    // dto.CreatedDate = BusinessManager.DateTimeNow();                   
                    //  var model = _GuardsRepo.InsertGuardsLeave(dto);
                  var model = _connection.InsertGuardsLeave(dto);
                    return model.ToString();
                }
            }
            catch (Exception ex)
            {
                result = ex.ToString();
            }
            return string.Empty;
        }
        //On Change Guard Get Client and Shift
        public ActionResult GetClientSift(int dropdownId,DateTime dateFrom, DateTime dateTo)
        {
            //var list = _uow.GuardScheduleDetailGuardLeaveRepository.GetFromProc("GuardScheduleDetailGuardLeave " + dropdownId + ",'" + dateFrom + "','" + dateTo + "'").FirstOrDefault();
            //  ViewBag.ClientList=list
            var list = _connection.GetGuardScheduleDetailGuardLeave(dropdownId);
            var singleval = list.FirstOrDefault();
            return Json(singleval,JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetClientsWithShiftDetails(int guardsId)
        {
            int BranchId = CookieHandler.BranchId;
            int OrganizationId = CookieHandler.OrganizationId;
            var lst = _connection.GetClientforguardsLeaves(BranchId, OrganizationId,guardsId);
            return Json(lst, JsonRequestBehavior.AllowGet);
        }
        public string Delete(int id)
        {
            if (id > 0)
            {
                _connection.DeleteGuardsLeave(id);
            }
            return string.Empty;
        }

        public void BindDropDownForLeaveBalance()
        {
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;            
            int Guards_ID = Convert.ToInt32(CookieHandler.Guards_ID);

            DateTime dateTo = BusinessManager.DateTimeNow();
            DateTime dateFrom = new DateTime(dateTo.Year, dateTo.Month, 1);
            //var guard = _uow.GuardDropDownForGuardLeaveRepository.GetFromProc("GuardDropDownForGuardLeave " + OrganizationID + "," + BranchID+",'"+dateFrom+"','"+dateTo+"'").Distinct();
            //List<SelectListItem> guardList = new SelectList(guard, "GuardId", "GuardName").ToList();
            //ViewBag.Guards = guardList;

            var guard = _GuardsRepo.GetGuardDropList(OrganizationID, BranchID);
           
            List<SelectListItem> guardList = new SelectList(guard, "Guards_ID", "GuardName").ToList();
            ViewBag.Guards = guardList;


            //var shiftType = _uow.ShiftTypeRepository.Get().Where(a => a.ShiftType_ID != (int)EnumShiftTypes.Both); // Old code Usman
            var shiftType = _uow.ShiftTypeRepository.Get(); // New Code Usman
            List<SelectListItem> shiftTypeList = new SelectList(shiftType, "ShiftType_ID", "Title").ToList();
            ViewBag.ShiftTypes = shiftTypeList;
            var clients = _uow.ClientDropDownRepository.GetFromProc("ClientDropDown " + OrganizationID + "," + BranchID).ToList();
            List<SelectListItem> clientsList = new SelectList(clients, "Clients_ID", "Title").ToList();
            ViewBag.Client = clientsList;

            var leaveTypes = _GuardsRepo.GetLeaveTypes().ToList();
            List<SelectListItem> leaveTypeList = new SelectList(leaveTypes, "leave_type_id", "leave_type_name").ToList();
            ViewBag.LeaveTypes = leaveTypeList;
        }

        public void BindDropDown()
        {
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            int Guards_ID = Convert.ToInt32(CookieHandler.Guards_ID);

            DateTime dateTo = BusinessManager.DateTimeNow();
            DateTime dateFrom = new DateTime(dateTo.Year, dateTo.Month, 1);
            //var guard = _uow.GuardDropDownForGuardLeaveRepository.GetFromProc("GuardDropDownForGuardLeave " + OrganizationID + "," + BranchID+",'"+dateFrom+"','"+dateTo+"'").Distinct();
            //List<SelectListItem> guardList = new SelectList(guard, "GuardId", "GuardName").ToList();
            //ViewBag.Guards = guardList;

            var guard = _GuardsRepo.GetGuardDropList(OrganizationID, BranchID);
            if (Guards_ID>0)
            {
                guard = guard.Where(w => w.Guards_ID == Guards_ID).ToList();
            }
            List<SelectListItem> guardList = new SelectList(guard, "Guards_ID", "GuardName").ToList();
            ViewBag.Guards = guardList;


            //var shiftType = _uow.ShiftTypeRepository.Get().Where(a => a.ShiftType_ID != (int)EnumShiftTypes.Both); // Old code Usman
            var shiftType = _uow.ShiftTypeRepository.Get(); // New Code Usman
            List<SelectListItem> shiftTypeList = new SelectList(shiftType, "ShiftType_ID", "Title").ToList();
            ViewBag.ShiftTypes = shiftTypeList;
            var clients = _uow.ClientDropDownRepository.GetFromProc("ClientDropDown " + OrganizationID + "," + BranchID).ToList();
            List<SelectListItem> clientsList = new SelectList(clients, "Clients_ID", "Title").ToList();
            ViewBag.Client = clientsList;

            var leaveTypes = _GuardsRepo.GetLeaveTypes().ToList();
            List<SelectListItem> leaveTypeList = new SelectList(leaveTypes, "leave_type_id", "leave_type_name").ToList();
            ViewBag.LeaveTypes = leaveTypeList;


            // var list = _uow.GuardScheduleDetailGuardLeaveRepository.GetFromProc("GuardScheduleDetailGuardLeave " + Guards_ID + ",'" + dateFrom + "','" + dateTo + "'");
            var list = _connection.GetGuardScheduleDetailGuardLeave(Guards_ID);
            //ViewBag.ClientList = list

            List<SelectListItem> ClientList = new SelectList(list.ToList(), "ClientId", "Client").ToList();
            ViewBag.ClientList = ClientList;

            if (Guards_ID > 0)
            {
                var guardShiftLocationLookup = _connection.GetGuardShiftLocationLookup(Guards_ID, BranchID);
                ViewBag.GuardShiftLocationLookupList = new SelectList(guardShiftLocationLookup, "DisplayId", "DispalyTitle");
            }
            else
            {
                var guardShiftLocationLookup = _connection.GetSP_ScheduleDropdown(BranchID, OrganizationID);
                ViewBag.GuardShiftLocationLookupList = new SelectList(guardShiftLocationLookup, "DisplayId", "DispalyTitle");
            }
        }

        public ActionResult GuardsLeaveBalances()
        {
            return View();
        }

        public ActionResult BindGuardLeaveBalance()
        {
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            var guardsLeave = _GuardsRepo.GetGuardLeaveBalances(OrganizationID, BranchID);
            return View(guardsLeave);
        }

        public ActionResult CrudGuardLeaveBalance(int id = 0)
        {
            GuardLeaveBalanceDTO dto = new GuardLeaveBalanceDTO();
            if (id > 0)
            {
                var model = _GuardsRepo.GetLeaveBalanceById(id);
                dto.LeaveBalance_ID = model.LeaveBalance_ID;
                dto.Guard_ID = model.Guard_ID;
                dto.CreatedBy_UserID = model.CreatedBy_UserID;
                dto.CreatedDateTime = model.CreatedDateTime;
                dto.AnnualLeaveBalance = model.AnnualLeaveBalance;
                dto.SickLeaveBalance = model.SickLeaveBalance;
                dto.FuneralLeaveBalance = model.FuneralLeaveBalance;
            }
            BindDropDownForLeaveBalance();
            return View(dto);
        }
        [HttpPost]
        public string CrudGuardLeaveBalance(GuardLeaveBalanceDTO dto)
        {
            string result = string.Empty;
            int LoginUserID = Convert.ToInt32(CookieHandler.LoginUserId);

            try
            {
                if (dto.LeaveBalance_ID > 0)
                {
                    _GuardsRepo.UpdateLeaveBalance(dto);
                }
                else
                {
                    dto.CreatedBy_UserID = LoginUserID;
                    dto.CreatedDateTime = BusinessManager.DateTimeNow();
                    _GuardsRepo.InsertLeaveBalance(dto);
                }
            }
            catch (Exception ex)
            {
                result = ex.ToString();
            }
            return string.Empty;
        }

        public ActionResult ManageGuardsShifts()
        {
            return View();
        }

        public ActionResult BindGuardShifts()
        {
            var guardShifts = _GuardsRepo.GetGuardShifts();
            return View(guardShifts);
        }

        public ActionResult CrudGuardShift(int id = 0)
        {
            ShiftTypeDTO dto = new ShiftTypeDTO();
            if (id > 0)
            {
                var model = _GuardsRepo.GetShiftById(id);
                dto.ShiftType_ID = model.ShiftType_ID;
                dto.Title = model.Title;
                dto.ShiftStartTime = model.ShiftStartTime;
                dto.ShiftEndTime = model.ShiftEndTime;
            }
            return View(dto);
        }

        [HttpPost]
        public string CrudGuardShift(string Title, string ShiftStartTime, string ShiftEndTime, int ShiftType_ID)
        {
            string result = string.Empty;
            ShiftTypeDTO dto = new ShiftTypeDTO();
            //string formats = @"h:mm tt";
            //string[] formats = { @"h\:mm\:ss", @"h:mm", @"h:mm tt", @"hh:mm tt" };
            //TimeSpan startTime = Convert.ToDateTime(ShiftStartTime).TimeOfDay;
            //TimeSpan endTime = Convert.ToDateTime(ShiftEndTime).TimeOfDay;

            dto.ShiftStartTime = Convert.ToDateTime(ShiftStartTime).TimeOfDay;
            dto.ShiftEndTime = Convert.ToDateTime(ShiftEndTime).TimeOfDay;

            dto.ShiftType_ID = ShiftType_ID;
            dto.Title = Title;
            //var successStart = TimeSpan.TryParseExact(ShiftStartTime, formats, CultureInfo.CurrentCulture, TimeSpanStyles.None, out startTime);
            //if (successStart)
            //{
            //    dto.ShiftStartTime = startTime;
            //}

            //var successEnd = TimeSpan.TryParseExact(ShiftEndTime, formats, CultureInfo.CurrentCulture, TimeSpanStyles.None, out endTime);
            //if (successEnd)
            //{
            //    dto.ShiftEndTime = endTime;
            //}

            try
            {
                if (dto.ShiftType_ID > 0)
                {
                    _GuardsRepo.UpdateGuardShift(dto);
                }
                else
                {
                    _GuardsRepo.InsertGuardShift(dto);
                }
            }
            catch (Exception ex)
            {
                result = ex.ToString();
            }
            return string.Empty;
        }

        public ActionResult GuardsLeaveBalancesById()
        {
            return View();
        }

        public ActionResult BindGuardLeaveBalanceById()
        {
            int LoginUserID = Convert.ToInt32(CookieHandler.LoginUserId);
            var guardsLeave = _GuardsRepo.GetGuardLeaveBalancesById(LoginUserID);
            return View(guardsLeave);
        }
        public ActionResult MySystemAlertsForGuards()
        {
            Guards_ID = CookieHandler.Guards_ID;
            var list = _connection.MySystemAlerts(Guards_ID).ToList();
            return View(list);
        }
        public ActionResult LoadScheduleDetailGuardAndClient()
        {
            List<ScheduleDetailGuardAndClientDTO> schedualList = new List<ScheduleDetailGuardAndClientDTO>();

            long Guards_ID = CookieHandler.Guards_ID;
            long UserProfile_Id = CookieHandler.LoginUserId;
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            int UserTypeId = CookieHandler.LoginUserTypeID;

            schedualList = _GuardsRepo.GetScheduleDetailGuardAndClient(OrganizationID, BranchID, Guards_ID, UserProfile_Id, UserTypeId);

            schedualList = schedualList.DistinctBy(w => w.GuardShift).ToList();// it was showing duplicate rcords
            return View(schedualList);
        }
        public ActionResult PrintEmployeeNotificationLeave(int id = 0)

        {
           

                SP_funeral_leave leavesList = new SP_funeral_leave();              
                //var guard = _GuardsRepo.GetGuardByUsersProfileId(loginUserId);
                leavesList = _connection.GetSP_Funeral_Leaves(id);
                return View(leavesList);
            
        }

        public ActionResult Notificationmessege()
        {
            int usertypeID = CookieHandler.LoginUserTypeID;
            int guardId = CookieHandler.Guards_ID;
           
            if (usertypeID == 1)
            {
                var list = _connection.GetSystemNotification().OrderByDescending(a => a.CreateDateTime).ToList();
                return View(list);
            }
            else if (usertypeID == 4) // GUARD Notifications
            {
                var list = _connection.GetSystemNotification().Where(a => a.AssignedToUserId == guardId).OrderByDescending(a => a.CreateDateTime).ToList();
                return View(list);
            }
            else
            {
                int UserID = Convert.ToInt32(CookieHandler.LoginUserId);
                // var list = _connection.SystemNotification().Where(a => a.AssignedToUserId == UserID).ToList();
                var list = _connection.GetSystemNotification().Where(a => a.AssignedToUserId == UserID).OrderByDescending(a => a.CreateDateTime).ToList();
                return View(list);
            }
        }

        public ActionResult FuneralLeaveReport(int id = 0)
        {
            SP_funeral_leave leavesList = new SP_funeral_leave();          
            leavesList = _connection.GetSP_Funeral_Leaves(id);
            return View(leavesList);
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