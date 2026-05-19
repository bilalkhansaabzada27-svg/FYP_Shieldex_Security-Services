using SSS.Common;
using SSS.Common.DTO;
using SSS.EF;
using SSS.Repo;
using SSS.Repo.AdminDTO;
using SSS.Repository.Implementation;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SSS.WebUI.Security;
namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageSupervisorRouteSheetController : Controller
    {
        // GET: ManageSupervisorRouteSheet
        private readonly UnitOfWork _uow = new UnitOfWork();
        MyRepository _connection = new MyRepository();
        AttendanceMasterDetailRepository _attendanceCconnection = new AttendanceMasterDetailRepository();

        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Bind()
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
            var attendance = _uow.AttendanceMasterAndDetailListRepository.GetFromProc("AttendanceMasterAndDetailList " + OrganizationID + "," + BranchID);
            return View(attendance);
        }
        public ActionResult MarkAttendance()
        {



            BindDropDown();
            return View();
        }
        [HttpPost]
        public ActionResult BindGuards(MarkAttendanceDTO dto, int id = 0)
        {
            AttendanceViewModel list = new AttendanceViewModel();
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    OrganizationID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    BranchID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}
            var existance = _uow.AttendanceMasterRepository.CheckExistance(w => w.AttendanceDate == dto.AttendanceDate && w.ShiftType_ID == dto.ShiftTypeId && w.Organization_ID == OrganizationID && w.Branch_ID == BranchID);
            if (existance)
            {
                ViewBag.AlreadExist = "Already Exist";
            }
            else
            {
                list.guardModel = _uow.GuardsListForAttendanceRepository.GetFromProc("GuardsListForAttendance " + OrganizationID + "," + BranchID + ",'" + dto.AttendanceDate + "'," + dto.ShiftTypeId).OrderBy(a => a.GuardCode).ToList();
                list.guardModel = list.guardModel.OrderBy(a => a.GuardCode).ToList();
                list.markDTO = dto;
            }

            return View(list);

        }
        public ActionResult BindGuardsEdit(int id = 0)
        {
            BindDropDown();
            //List<AttendanceMasterDetailEdit_Result> list = new List<AttendanceMasterDetailEdit_Result>();
            List<AttendanceDetailDTO> list = new List<AttendanceDetailDTO>();
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    OrganizationID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    BranchID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}
            if (id > 0)
            {
                //list = _uow.AttendanceMasterDetailEditRepository.GetFromProc("AttendanceMasterDetailEdit " + OrganizationID + "," + BranchID + "," + id).ToList();
                list = _attendanceCconnection.GetAttendanceDetailUpdateData(OrganizationID, BranchID, id);
                list = list.OrderBy(a => a.GuardCode).ToList();
            }
            return View(list);

        }

        [HttpPost]
        public string SaveAttendance(DateTime AttDate, int Shift, List<int> guardsId, List<byte> Assignment, List<int> clients, List<byte> Status, List<decimal> cashDaily, List<decimal> cashOT, List<decimal> rateDaily, List<decimal> rateOT, List<int> hoursOT, List<string> remarks, List<string> checkIns, List<string> checkOuts = null, int ddlShiftId = 0, List<int> attDetailIds = null, int id = 0)
        {
            string result = string.Empty;
            AttendanceMasterDTO master = new AttendanceMasterDTO();
            string[] formats = { "hhmm", "hmm", @"hh\:mm", @"h\:mm\:ss", @"h:mm", @"h:mm tt", @"dd/mm/yyyy HH:mm:ss tt", @"mm/dd/yyyy hh:mm:ss tt" };

            if (CookieHandler.OrganizationId > 0)
            {
                master.Organization_ID = CookieHandler.OrganizationId;
            }
            if (CookieHandler.BranchId > 0)
            {
                master.Branch_ID = CookieHandler.BranchId;
            }
            if (CookieHandler.LoginUserId > 0)
            {
                master.UsersProfile_ID = Convert.ToInt32(CookieHandler.LoginUserId);
            }

            try
            {
                if (id > 0)
                {
                    if (Shift != ddlShiftId)
                    {
                        var shiftData = _attendanceCconnection.GetShiftById(Shift);
                        var checkoutDatetime = DateTime.TryParseExact(shiftData.ShiftTimeTo.ToString("h:mm tt"), formats, CultureInfo.CurrentCulture, DateTimeStyles.None, out AttDate);
                        if (checkoutDatetime)
                        {
                            _attendanceCconnection.UpdateAttendanceCheckout(master.Organization_ID, master.Branch_ID, master.UsersProfile_ID, AttDate);
                        }

                        master.AttendanceDate = AttDate;
                        master.CreatedDate = BusinessManager.DateTimeNow();
                        master.Remarks = "Attendance Master";
                        master.ShiftType_ID = ddlShiftId;
                        for (int i = 0; i < guardsId.Count(); i++)
                        {
                            List<AttendanceDetailDTO> detailsList = new List<AttendanceDetailDTO>();
                            AttendanceDetailDTO detail = new AttendanceDetailDTO();
                            detail.AssignmentType_ID = Assignment[i];
                            detail.AttendanceMaster_ID = master.AttendanceMaster_ID;
                            detail.AttendanceStatus_ID = Status[i];
                            detail.CashDaily = cashDaily[i];
                            detail.CashOT = cashOT[i];
                            detail.Clients_ID = clients[i];
                            detail.Guards_ID = guardsId[i];
                            detail.OTHours = hoursOT[i];
                            detail.RateDaily = rateDaily[i];
                            detail.RateOT = rateOT[i];
                            detail.Remarks = remarks[i];
                            if (checkIns[i] != null)
                            {
                                //https://stackoverflow.com/questions/45938786/parsing-am-pm-time-string-to-timespan found difficult - DEV link
                                var success = DateTime.TryParseExact(checkIns[i].ToString(), formats, CultureInfo.CurrentCulture, DateTimeStyles.None, out AttDate);
                                if (success)
                                {
                                    detail.CheckInTime = AttDate.ToString();
                                }
                                else
                                {
                                    detail.CheckInTime = null;
                                }
                            }
                            detail.HoursWorked = 0;
                            detailsList.Add(detail);
                            _attendanceCconnection.InsertAttendanceCheckInOutRecords(master, detailsList);
                        }
                    }
                    else
                    {
                        for (int i = 0; i < guardsId.Count(); i++)
                        {
                            List<AttendanceDetailDTO> detailsList = new List<AttendanceDetailDTO>();
                            AttendanceDetailDTO detail = new AttendanceDetailDTO();
                            detail = _attendanceCconnection.AttendanceDetailGetById(attDetailIds[i]);
                            detail.AssignmentType_ID = Assignment[i];
                            detail.AttendanceMaster_ID = id;
                            detail.AttendanceStatus_ID = Status[i];
                            detail.CashDaily = cashDaily[i];
                            detail.CashOT = cashOT[i];
                            detail.Clients_ID = clients[i];
                            detail.Guards_ID = guardsId[i];
                            detail.OTHours = hoursOT[i];
                            detail.RateDaily = rateDaily[i];
                            detail.RateOT = rateOT[i];
                            if (checkIns[i] != null)
                            {
                                //https://stackoverflow.com/questions/45938786/parsing-am-pm-time-string-to-timespan found difficult - DEV link
                                var success = DateTime.TryParseExact(checkIns[i].ToString(), formats, CultureInfo.CurrentCulture, DateTimeStyles.None, out AttDate);
                                if (success)
                                {
                                    detail.CheckInTime = AttDate.ToString();
                                }
                                else
                                {
                                    detail.CheckInTime = null;
                                }
                            }
                            if (checkOuts[i] != null)
                            {
                                //https://stackoverflow.com/questions/45938786/parsing-am-pm-time-string-to-timespan found difficult - DEV link
                                var success = DateTime.TryParseExact(checkOuts[i].ToString(), formats, CultureInfo.CurrentCulture, DateTimeStyles.None, out AttDate);
                                if (success)
                                {
                                    detail.CheckOutTime = AttDate.ToString();
                                }
                                else
                                {
                                    detail.CheckOutTime = null;
                                }
                            }
                            detail.Remarks = remarks[i];
                            _attendanceCconnection.UpdateAttendanceDetail(detail);
                        }
                    }
                }
                else
                {
                    master.AttendanceDate = AttDate;
                    master.CreatedDate = BusinessManager.DateTimeNow();
                    master.Remarks = "Attendance Master";
                    master.ShiftType_ID = Shift;
                    for (int i = 0; i < guardsId.Count(); i++)
                    {
                        List<AttendanceDetailDTO> detailsList = new List<AttendanceDetailDTO>();
                        AttendanceDetailDTO detail = new AttendanceDetailDTO();
                        detail.AssignmentType_ID = Assignment[i];
                        detail.AttendanceMaster_ID = master.AttendanceMaster_ID;
                        detail.AttendanceStatus_ID = Status[i];
                        detail.CashDaily = cashDaily[i];
                        detail.CashOT = cashOT[i];
                        detail.Clients_ID = clients[i];
                        detail.Guards_ID = guardsId[i];
                        detail.OTHours = hoursOT[i];
                        detail.RateDaily = rateDaily[i];
                        detail.RateOT = rateOT[i];
                        detail.Remarks = remarks[i];
                        if (checkIns[i] != null)
                        {
                            //https://stackoverflow.com/questions/45938786/parsing-am-pm-time-string-to-timespan found difficult - DEV link
                            var success = DateTime.TryParseExact(checkIns[i].ToString(), formats, CultureInfo.CurrentCulture, DateTimeStyles.None, out AttDate);
                            if (success)
                            {
                                detail.CheckInTime = AttDate.ToString();
                            }
                            else
                            {
                                detail.CheckInTime = null;
                            }
                        }
                        detail.HoursWorked = 0;
                        detailsList.Add(detail);
                        _attendanceCconnection.InsertAttendanceCheckInOutRecords(master, detailsList);
                    }
                }
            }
            catch (Exception ex)
            {
                result = ex.ToString();
            }

            return result;
        }

        public ActionResult BindReplacement(int id, int shift, DateTime date)
        {
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    OrganizationID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    BranchID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}
            var replacement = _uow.AbsentGuardsForReplacementRepository.GetFromProc("AbsentGuardsForReplacement " + OrganizationID + "," + BranchID + "," + id).ToList();
            var guard = _uow.ReplacementAvailableGuardsRepository.GetFromProc("ReplacementAvailableGuards " + shift + "," + OrganizationID + "," + BranchID + ",'" + date + "'");
            List<SelectListItem> guardList = new SelectList(guard, "Guards_ID", "GuardName").ToList();
            ViewBag.Guards = guardList;
            return View(replacement);
        }
        public string SaveReplacement(List<int> attDetailID, List<int> ReplacedGuard_ID, List<string> WalkingGuard, List<decimal> CashPaid, List<decimal> CashPaidAgree, List<string> ReMaraks)
        {
            string result = string.Empty;
            AttendanceDetail detail = new AttendanceDetail();
            try
            {
                if (attDetailID.Count() > 0)
                {
                    for (int i = 0; i < attDetailID.Count(); i++)
                    {
                        detail = _uow.AttendanceDetailRepository.GetByID(attDetailID[i]);
                        detail.ReplacedGuard_ID = ReplacedGuard_ID[i];
                        detail.ReplacedCashPaid = CashPaid[i];
                        detail.ReplacedCashPaidAgree = CashPaidAgree[i];
                        if (!string.IsNullOrEmpty(WalkingGuard[i]))
                        {
                            detail.WalkingGuard = WalkingGuard[i];
                        }
                        else
                        {
                            detail.WalkingGuard = null;
                        }
                        detail.ReplacementRemarks = ReMaraks[i];
                        _uow.AttendanceDetailRepository.Update(detail);
                        _uow.Save();
                    }
                }
            }
            catch (Exception ex)
            {
                result = ex.ToString();
            }
            return result;
        }
        public ActionResult AttendanceReport()

        {
            BindDropDown();
            return View();
        }
        public ActionResult LoadAttendanceReport(AttendanceReportDTO dto)
        {
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            //int assignmentType = 0;
            //int shiftType = 0;

            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    OrganizationID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    BranchID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}
            int Guards_ID = 0;
            if (CookieHandler.Guards_ID > 0 && CookieHandler.GuardsTypeID == (int)EnumguardType.SecurityGuards)
            {
                Guards_ID = CookieHandler.Guards_ID;
                var report_gd = _uow.AttendanceReportRepository.GetFromProc("AttendanceReport '" + dto.FromDate + "','" + dto.ToDate + "'," + dto.ShiftiTypeID + "," + dto.AssignmentTypeID + "," + OrganizationID + "," + BranchID).Where(a => a.Guards_ID == Guards_ID).ToList();
                var listForSession_gd = _connection.GetSupervisorRouteSheet(Convert.ToDateTime(dto.FromDate), Convert.ToDateTime(dto.ToDate), dto.ShiftiTypeID, dto.AssignmentTypeID, OrganizationID, BranchID).Where(a => a.Guards_ID == Guards_ID).ToList();
                Session["sss"] = listForSession_gd;
                return View(report_gd);
            }

            var report = _uow.AttendanceReportRepository.GetFromProc("AttendanceReport '" + dto.FromDate + "','" + dto.ToDate + "'," + dto.ShiftiTypeID + "," + dto.AssignmentTypeID + "," + OrganizationID + "," + BranchID).ToList();
            var listForSession = _connection.GetSupervisorRouteSheet(Convert.ToDateTime(dto.FromDate), Convert.ToDateTime(dto.ToDate), dto.ShiftiTypeID, dto.AssignmentTypeID, OrganizationID, BranchID).ToList();
            Session["sss"] = listForSession;

            return View(report);
        }
        public string Delete(int id)
        {
            if (id > 0)
            {
                var master = _uow.AttendanceMasterRepository.GetByID(id);
                var detail = _uow.AttendanceDetailRepository.Get().Where(a => a.AttendanceMaster_ID == id);
                foreach (var item in detail)
                {
                    _uow.AttendanceDetailRepository.Delete(item.AttendanceDetail_ID);
                }
                _uow.AttendanceMasterRepository.Delete(id);
                _uow.Save();
            }
            return string.Empty;
        }
        public ActionResult FindRate(int id, string date)
        {
            DateTime toDate = Convert.ToDateTime(date);
            int days = DateTime.DaysInMonth(toDate.Year, toDate.Month);
            var guard = _uow.GuardRepository.GetByID(id);
            GuardRateDTO dto = new GuardRateDTO();
            decimal perShift = guard.Pay / days;
            decimal perHour = perShift / 12;
            dto.RatePerShift = Math.Round(perShift, 2);
            dto.RatePerHour = Math.Round(perHour, 2);
            return Json(dto, JsonRequestBehavior.AllowGet);
        }

        private void BindDropDown()
        {
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            
            //var shiftType = _uow.ShiftTypeRepository.Get().Where(a => a.ShiftType_ID != (int)EnumShiftTypes.Both); // Old code Usman
            var shiftType = _uow.ShiftTypeRepository.Get(); // New Code Usman
            List<SelectListItem> shiftTypeList = new SelectList(shiftType, "ShiftType_ID", "Title").ToList();
            ViewBag.ShiftTypes = shiftTypeList;
            var shiftTypeAll = _uow.ShiftTypeRepository.Get();
            List<SelectListItem> shiftTypeListAll = new SelectList(shiftTypeAll, "ShiftType_ID", "Title").ToList();
            ViewBag.ShiftTypesAll = shiftTypeListAll;
            var assignmentType = _uow.AssignmentTypeRepository.Get();
            List<SelectListItem> assignmentTypeList = new SelectList(assignmentType, "AssignmentTypeId", "Title").ToList();
            ViewBag.AssignmentType = assignmentTypeList;
        }

        public ActionResult CheckInOutList()
        {
            return View();
        }

        public ActionResult BindCheckInOutList()
        {
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            int UsersProfileID = Convert.ToInt32(CookieHandler.LoginUserId);
           
            var attendaneList = _attendanceCconnection.GetAttendanceMastersAndDetails(OrganizationID, BranchID, UsersProfileID);
            return View(attendaneList);
        }

        public ActionResult MarkAttendanceCheckInOut()
        {
            if (CookieHandler.Guards_ID > 0)
            {
                double currentLat = 0;// 31.642390;
                double currentLon = 0;// 74.821220;

                if (Session["lat"] != null)
                {
                    double.TryParse(Session["lat"].ToString(), out currentLat);
                    double.TryParse(Session["lon"].ToString(), out currentLon);

                }
                ValidateGuardAttendanceLocationDTO location = new ValidateGuardAttendanceLocationDTO();
                using (AdminRepository r = new AdminRepository())
                {
                    int guarid = 0;
                    int.TryParse(CookieHandler.Guards_ID.ToString(), out guarid);
                    location = r.ValidateGuardAttendanceLocation(guarid);

                    if (location != null)
                    {
                        UserGeoLocation gg = new UserGeoLocation();

                        // var gg = GeoHelper.GetUserLocation();
                        //if (gg != null)
                        //{
                        //    if (gg.loc.Contains(","))
                        //    {
                        //        string[] l2 = gg.loc.Split(',');
                        //        currentLat = Convert.ToDouble(l2[0].ToString());
                        //        currentLon = Convert.ToDouble(l2[1].ToString());

                        //    }
                        //}
                        // Location location = new Location();
                        gg.loc = "User loc: " + currentLat + "," + currentLon + " Client loc:" + location.Latitude + "," + location.Longitude;

                        var distance = GeoHelper.CalculateDistance((double)location.Latitude, (double)location.Longitude, currentLat, currentLon);
                        gg.DistanceInMeters = distance;
                        var isInside = distance <= 100; // Check if within 1 km
                        gg.isInside = isInside;
                        TempData["UserGeoLocation"] = gg;

                    }




                }

            }


            List<AttendanceMasterDTO> attMaster = new List<AttendanceMasterDTO>();
            DateTime todayDate = DateTime.Today;
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            int UsersProfileID = CookieHandler.OrganizationId;
            
            attMaster = _attendanceCconnection.CheckAttendanceCheckInOut(OrganizationID, BranchID, UsersProfileID, todayDate);
            return View(attMaster);
        }

        [HttpPost]
        public string MarkAttendanceCheckInOut(string submit)
        {
            string result = string.Empty;
            AttendanceMasterDTO attMaster = new AttendanceMasterDTO();
            List<AttendanceDetailDTO> attDetails = new List<AttendanceDetailDTO>();
            DateTime todayDatetime = DateTime.Now;
            if (CookieHandler.OrganizationId > 0)
            {
                attMaster.Organization_ID = CookieHandler.OrganizationId;
            }
            if (CookieHandler.BranchId > 0)
            {
                attMaster.Branch_ID = CookieHandler.BranchId;
            }
            if (CookieHandler.LoginUserId > 0)
            {
                attMaster.UsersProfile_ID = Convert.ToInt32(CookieHandler.LoginUserId);
            }
            var list = _attendanceCconnection.GetGuardSchedulesByUsersProfileId(attMaster.UsersProfile_ID, todayDatetime, todayDatetime).FirstOrDefault();
            if (list == null)
            {
                result = "Please define your shift before apply attendance.";
                return result;

            }
            else
            {
                if (!string.IsNullOrEmpty(submit) && submit == "checkin")
                {
                    attMaster.ShiftType_ID = list.ShiftTypeId;
                    attMaster.AttendanceDate = todayDatetime;
                    attMaster.CreatedDate = todayDatetime;
                    attMaster.Remarks = "Attendance Master";

                    AttendanceDetailDTO attDetail = new AttendanceDetailDTO();
                    attDetail.AttendanceStatus_ID = 1;
                    attDetail.AssignmentType_ID = list.AssignmentTypeId;
                    attDetail.Guards_ID = list.GuardId;
                    attDetail.Clients_ID = list.ClientId;
                    attDetail.Remarks = "";
                    attDetail.CashDaily = 0;
                    attDetail.CashOT = 0;
                    attDetail.RateDaily = 0;
                    attDetail.RateOT = 0;
                    attDetail.OTHours = 0;
                    attDetail.LocationIP = "12345";
                    //attDetail.CheckInTime = todayDatetime.ToString("hh:mm tt");
                    attDetail.CheckInTime = todayDatetime.ToString();
                    attDetail.HoursWorked = 0;
                    attDetail.Latitude = "12345";
                    attDetail.Longitude = "12345";
                    attDetails.Add(attDetail);
                    _attendanceCconnection.InsertAttendanceCheckInOutRecords(attMaster, attDetails);
                }
                else
                {
                    _attendanceCconnection.UpdateAttendanceCheckout(attMaster.Organization_ID, attMaster.Branch_ID, attMaster.UsersProfile_ID, todayDatetime);
                }
            }

            //List<AttendanceMasterDTO> inOutList = new List<AttendanceMasterDTO>();
            //inOutList = _attendanceCconnection.CheckAttendanceCheckInOut(attMaster.Organization_ID, attMaster.Branch_ID, attMaster.UsersProfile_ID, todayDatetime);

            return result;
        }

        public ActionResult CheckInOutHistoryReport()
        {
            return View();
        }

        public ActionResult BindCheckInOutHistoryReport()
        {
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            int UsersProfileID = Convert.ToInt32(CookieHandler.LoginUserId);
            
            var attendaneList = _attendanceCconnection.GetAttendanceMastersAndDetails(OrganizationID, BranchID, UsersProfileID);
            return View(attendaneList);
        }

        public ActionResult AutoCheckout()
        {
            return View();
        }
        [HttpPost]
        public ActionResult AutoCheckout(FormCollection fc)
        {
            string result = string.Empty;
            DateTime todayDatetime = DateTime.Now;
            _attendanceCconnection.AutoCheckoutGuardsByShiftEnd(todayDatetime);
            return View(result);
        }

        public ActionResult PrintSupervisorRouteSheet()
        {

            List<SSS.Repo.Model.SupervisorRouteSheetReport> lst = new List<SSS.Repo.Model.SupervisorRouteSheetReport>();
            if (Session["sss"] != null)
            {
                lst = Session["sss"] as List<SSS.Repo.Model.SupervisorRouteSheetReport>;
            }
            //  var report = _uow.AttendanceReportRepository.GetFromProc("AttendanceReport '" + dto.FromDate + "','" + dto.ToDate + "'," + dto.ShiftiTypeID + "," + dto.AssignmentTypeID + "," + OrganizationID + "," + BranchID).Where(a=>a.ShiftType_ID==id).ToList();
            return View(lst);
        }
    }
}