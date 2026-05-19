using SSS.Common;
using SSS.Common.DTO;
using SSS.WebUI.Security;
using SSS.EF;
using SSS.Repository.Implementation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SSS.Repo;
using SSS.Repo.AdminDTO;
using System.Web.Services.Description;
using System.Globalization;
using static SSS.WebUI.Controllers.MyLocationController;

namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageAttendanceController : Controller
    {
        private readonly UnitOfWork _uow = new UnitOfWork();
        AttendanceMasterDetailRepository _attendanceCconnection = new AttendanceMasterDetailRepository();
        MyRepository _connection = new MyRepository();
        // GET: ManageAttendance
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
            // var attendance = _uow.AttendanceMasterAndDetailListRepository.GetFromProc("AttendanceMasterAndDetailList " + OrganizationID + "," + BranchID);
            var attendance = _connection.AttendanceMasterAndDetailList(OrganizationID, BranchID).ToList();
            return View(attendance);
        }
        public ActionResult MarkAttendance()
        {
          
             
           
            BindDropDown();
            return View();
        }

        [HttpPost]
        public ActionResult BindGuardList(MarkAttendanceDTO dto, int id = 0)
        {
            int clientLocationShiftTypeId = 0;
            int clientID = 0;
            int ClientsLocationId = 0;
            if (dto.DisplayId != null)
            {
                string[] l2 = dto.DisplayId.Split('-');
                clientID = Convert.ToInt32(l2[0].ToString());
                clientLocationShiftTypeId = Convert.ToInt32(l2[1].ToString());
                ClientsLocationId = Convert.ToInt32(l2[2].ToString());
            }
           
            dto.ShiftTypeId = clientLocationShiftTypeId;
            AttendanceViewModel list = new AttendanceViewModel();
            list.guardModel = new List<GuardsListForAttendance_Result>();
            list.markDTO = new MarkAttendanceDTO();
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
            var existance = _uow.AttendanceMasterRepository.CheckExistance(w => w.AttendanceDate == dto.AttendanceDate && w.ShiftType_ID == dto.ShiftTypeId && w.Organization_ID == OrganizationID && w.Branch_ID == BranchID);
            if (existance)
            {
                ViewBag.AlreadyExist = "Attendance for this date already exists.";
            }
            else
            {
                list.guardModel = _uow.GuardsListForAttendanceRepository.GetFromProc("GuardsListForAttendance " + OrganizationID + "," + BranchID + ",'" + dto.AttendanceDate + "'," + dto.ShiftTypeId).OrderBy(a => a.GuardCode).ToList();
                list.guardModel = list.guardModel.Where(a => a.ShiftTypeId == clientLocationShiftTypeId).OrderBy(a => a.GuardCode).ToList();
                list.markDTO = dto;
                if(list.guardModel.Count == 0)
                {
                    ViewBag.AlreadyExist = "No data available";
                }
            }

            return View(list);

        }
        private DateTime? ParseNullableDate(string dateValue)
        {
            if (string.IsNullOrWhiteSpace(dateValue))
                return null;

            if (DateTime.TryParseExact(dateValue, "MM/dd/yyyy",
                                       CultureInfo.InvariantCulture,
                                       DateTimeStyles.None,
                                       out DateTime parsedDate))
            {
                return parsedDate;
            }

            return null;
        }

        [HttpPost]
        public ActionResult BindGuards(MarkAttendanceDTO dto, int id = 0)
        {
            int clientLocationShiftTypeId = 0;
            int clientID = 0;
            int ClientsLocationId = 0;
            if(dto.DisplayId != null)
            {
                string[] l2 = dto.DisplayId.Split('-');
                clientID = Convert.ToInt32(l2[0].ToString());
                clientLocationShiftTypeId = Convert.ToInt32(l2[1].ToString());
                ClientsLocationId = Convert.ToInt32(l2[2].ToString());
            }

            dto.ShiftTypeId = clientLocationShiftTypeId;
            AttendanceViewModel list = new AttendanceViewModel();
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
            var existance = _uow.AttendanceMasterRepository.CheckExistance(w => w.AttendanceDate == dto.AttendanceDate && w.ShiftType_ID == dto.ShiftTypeId && w.Organization_ID == OrganizationID && w.Branch_ID == BranchID);
            if (existance)
            {
                ViewBag.AlreadExist = "Already Exist";
            }
            else
            {
                list.guardModel = _uow.GuardsListForAttendanceRepository.GetFromProc("GuardsListForAttendance " + OrganizationID + "," + BranchID + ",'" + dto.AttendanceDate + "'," + dto.ShiftTypeId).OrderBy(a=>a.GuardCode).ToList();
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
            if (id > 0)
            {
                //list = _uow.AttendanceMasterDetailEditRepository.GetFromProc("AttendanceMasterDetailEdit " + OrganizationID + "," + BranchID + "," + id).ToList();
                list = _attendanceCconnection.GetAttendanceDetailUpdateData(OrganizationID, BranchID, id);
                list = list.OrderBy(a => a.GuardCode).ToList();
            }
            return View(list);

        }

        // Old function with Cash/Rate daily comment by Usman
        //[HttpPost]
        //public string SaveAttendance(DateTime AttDate, int Shift, List<int> guardsId, List<byte> Assignment, List<int> clients, List<byte> Status, List<decimal> cashDaily, List<decimal> cashOT, List<decimal> rateDaily, List<decimal> rateOT, List<int> hoursOT, List<string> remarks, List<string> checkIns, List<string> checkOuts = null, List<int> attDetailIds = null, int id = 0)
        //{
        //    string result = string.Empty;
        //    AttendanceMasterDTO master = new AttendanceMasterDTO();
        //    string[] formats = { "hhmm", "hmm", @"hh\:mm", @"h\:mm\:ss", @"h:mm", @"h:mm tt", @"dd/mm/yyyy HH:mm:ss tt", @"mm/dd/yyyy hh:mm:ss tt" };

        //    if (Session[SessionKeyItems.OrganizationID] != null)
        //    {
        //        master.Organization_ID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
        //    }
        //    if (Session[SessionKeyItems.BranchID] != null)
        //    {
        //        master.Branch_ID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
        //    }
        //    if (Session[SessionKeyItems.LoginUserID] != null)
        //    {
        //        master.UsersProfile_ID = Convert.ToInt32(Session[SessionKeyItems.LoginUserID]);
        //    }

        //    try
        //    {
        //        if (id > 0)
        //        {
        //            // Excluded the working of Shift change from this edit screen

        //            //if (Shift != ddlShiftId)
        //            //{
        //            //    var shiftData = _attendanceCconnection.GetShiftById(Shift);
        //            //    var checkoutDatetime = DateTime.TryParseExact(shiftData.ShiftTimeTo.ToString("h:mm tt"), formats, CultureInfo.CurrentCulture, DateTimeStyles.None, out AttDate);
        //            //    if (checkoutDatetime)
        //            //    {
        //            //        _attendanceCconnection.UpdateAttendanceCheckout(master.Organization_ID, master.Branch_ID, master.UsersProfile_ID, AttDate);
        //            //    }

        //            //    master.AttendanceDate = AttDate;
        //            //    master.CreatedDate = BusinessManager.DateTimeNow();
        //            //    master.Remarks = "Attendance Master";
        //            //    master.ShiftType_ID = ddlShiftId;
        //            //    for (int i = 0; i < guardsId.Count(); i++)
        //            //    {
        //            //        List<AttendanceDetailDTO> detailsList = new List<AttendanceDetailDTO>();
        //            //        AttendanceDetailDTO detail = new AttendanceDetailDTO();
        //            //        detail.AssignmentType_ID = Assignment[i];
        //            //        detail.AttendanceMaster_ID = master.AttendanceMaster_ID;
        //            //        detail.AttendanceStatus_ID = Status[i];
        //            //        detail.CashDaily = cashDaily[i];
        //            //        detail.CashOT = cashOT[i];
        //            //        detail.Clients_ID = clients[i];
        //            //        detail.Guards_ID = guardsId[i];
        //            //        detail.OTHours = hoursOT[i];
        //            //        detail.RateDaily = rateDaily[i];
        //            //        detail.RateOT = rateOT[i];
        //            //        detail.Remarks = remarks[i];
        //            //        if (checkIns[i] != null)
        //            //        {
        //            //            //https://stackoverflow.com/questions/45938786/parsing-am-pm-time-string-to-timespan found difficult - DEV link
        //            //            var success = DateTime.TryParseExact(checkIns[i].ToString(), formats, CultureInfo.CurrentCulture, DateTimeStyles.None, out AttDate);
        //            //            if (success)
        //            //            {
        //            //                detail.CheckInTime = AttDate.ToString();
        //            //            }
        //            //            else
        //            //            {
        //            //                detail.CheckInTime = null;
        //            //            }
        //            //        }
        //            //        detail.HoursWorked = 0;
        //            //        detailsList.Add(detail);
        //            //        _attendanceCconnection.InsertAttendanceCheckInOutRecords(master, detailsList);
        //            //    }
        //            //}
        //            //else
        //            //{
        //            //    for (int i = 0; i < guardsId.Count(); i++)
        //            //    {
        //            //        List<AttendanceDetailDTO> detailsList = new List<AttendanceDetailDTO>();
        //            //        AttendanceDetailDTO detail = new AttendanceDetailDTO();
        //            //        detail = _attendanceCconnection.AttendanceDetailGetById(attDetailIds[i]);
        //            //        detail.AssignmentType_ID = Assignment[i];
        //            //        detail.AttendanceMaster_ID = id;
        //            //        detail.AttendanceStatus_ID = Status[i];
        //            //        detail.CashDaily = cashDaily[i];
        //            //        detail.CashOT = cashOT[i];
        //            //        detail.Clients_ID = clients[i];
        //            //        detail.Guards_ID = guardsId[i];
        //            //        detail.OTHours = hoursOT[i];
        //            //        detail.RateDaily = rateDaily[i];
        //            //        detail.RateOT = rateOT[i];
        //            //        if (checkIns[i] != null)
        //            //        {
        //            //            //https://stackoverflow.com/questions/45938786/parsing-am-pm-time-string-to-timespan found difficult - DEV link
        //            //            var success = DateTime.TryParseExact(checkIns[i].ToString(), formats, CultureInfo.CurrentCulture, DateTimeStyles.None, out AttDate);
        //            //            if (success)
        //            //            {
        //            //                detail.CheckInTime = AttDate.ToString();
        //            //            }
        //            //            else
        //            //            {
        //            //                detail.CheckInTime = null;
        //            //            }
        //            //        }
        //            //        if (checkOuts[i] != null)
        //            //        {
        //            //            //https://stackoverflow.com/questions/45938786/parsing-am-pm-time-string-to-timespan found difficult - DEV link
        //            //            var success = DateTime.TryParseExact(checkOuts[i].ToString(), formats, CultureInfo.CurrentCulture, DateTimeStyles.None, out AttDate);
        //            //            if (success)
        //            //            {
        //            //                detail.CheckOutTime = AttDate.ToString();
        //            //            }
        //            //            else
        //            //            {
        //            //                detail.CheckOutTime = null;
        //            //            }
        //            //        }
        //            //        detail.Remarks = remarks[i];
        //            //        _attendanceCconnection.UpdateAttendanceDetail(detail);
        //            //    }
        //            //}

        //            for (int i = 0; i < guardsId.Count(); i++)
        //            {
        //                List<AttendanceDetailDTO> detailsList = new List<AttendanceDetailDTO>();
        //                AttendanceDetailDTO detail = new AttendanceDetailDTO();
        //                detail = _attendanceCconnection.AttendanceDetailGetById(attDetailIds[i]);
        //                detail.AssignmentType_ID = Assignment[i];
        //                detail.AttendanceMaster_ID = id;
        //                detail.AttendanceStatus_ID = Status[i];
        //                detail.CashDaily = cashDaily[i];
        //                detail.CashOT = cashOT[i];
        //                detail.Clients_ID = clients[i];
        //                detail.Guards_ID = guardsId[i];
        //                detail.OTHours = hoursOT[i];
        //                detail.RateDaily = rateDaily[i];
        //                detail.RateOT = rateOT[i];
        //                if (checkIns[i] != null)
        //                {
        //                    //https://stackoverflow.com/questions/45938786/parsing-am-pm-time-string-to-timespan found difficult - DEV link
        //                    var success = DateTime.TryParseExact(checkIns[i].ToString(), formats, CultureInfo.CurrentCulture, DateTimeStyles.None, out AttDate);
        //                    if (success)
        //                    {
        //                        detail.CheckInTime = AttDate.ToString();
        //                    }
        //                    else
        //                    {
        //                        detail.CheckInTime = null;
        //                    }
        //                }
        //                if (checkOuts[i] != null)
        //                {
        //                    //https://stackoverflow.com/questions/45938786/parsing-am-pm-time-string-to-timespan found difficult - DEV link
        //                    var success = DateTime.TryParseExact(checkOuts[i].ToString(), formats, CultureInfo.CurrentCulture, DateTimeStyles.None, out AttDate);
        //                    if (success)
        //                    {
        //                        detail.CheckOutTime = AttDate.ToString();
        //                    }
        //                    else
        //                    {
        //                        detail.CheckOutTime = null;
        //                    }
        //                }
        //                detail.Remarks = remarks[i];
        //                _attendanceCconnection.UpdateAttendanceDetail(detail);
        //            }

        //        }
        //        else
        //        {
        //            master.AttendanceDate = AttDate;
        //            master.CreatedDate = BusinessManager.DateTimeNow();
        //            master.Remarks = "Attendance Master";
        //            master.ShiftType_ID = Shift;
        //            for (int i = 0; i < guardsId.Count(); i++)
        //            {
        //                List<AttendanceDetailDTO> detailsList = new List<AttendanceDetailDTO>();
        //                AttendanceDetailDTO detail = new AttendanceDetailDTO();
        //                detail.AssignmentType_ID = Assignment[i];
        //                detail.AttendanceMaster_ID = master.AttendanceMaster_ID;
        //                detail.AttendanceStatus_ID = Status[i];
        //                detail.CashDaily = cashDaily[i];
        //                detail.CashOT = cashOT[i];
        //                detail.Clients_ID = clients[i];
        //                detail.Guards_ID = guardsId[i];
        //                detail.OTHours = hoursOT[i];
        //                detail.RateDaily = rateDaily[i];
        //                detail.RateOT = rateOT[i];
        //                detail.Remarks = remarks[i];
        //                if (checkIns[i] != null)
        //                {
        //                    //https://stackoverflow.com/questions/45938786/parsing-am-pm-time-string-to-timespan found difficult - DEV link
        //                    var success = DateTime.TryParseExact(checkIns[i].ToString(), formats, CultureInfo.CurrentCulture, DateTimeStyles.None, out AttDate);
        //                    if (success)
        //                    {
        //                        detail.CheckInTime = AttDate.ToString();
        //                    }
        //                    else
        //                    {
        //                        detail.CheckInTime = null;
        //                    }
        //                }
        //                detail.HoursWorked = 0;
        //                detailsList.Add(detail);
        //                _attendanceCconnection.InsertAttendanceCheckInOutRecords(master, detailsList);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        result = ex.ToString();
        //    }

        //    return result;
        //}


        [HttpPost]
        public string SaveAttendance(DateTime AttDate, int Shift, List<int> guardsId, List<byte> Assignment, List<int> clients, List<byte> Status, List<decimal> cashOT, List<decimal> rateOT, List<int> hoursOT, List<string> remarks, List<string> checkIns, List<string> checkOuts = null, List<int> attDetailIds = null, int id = 0)
        {
            string result = string.Empty;
            AttendanceMasterDTO master = new AttendanceMasterDTO();
            string[] formats = { "hhmm", "hmm", @"hh\:mm", @"h\:mm\:ss", @"h:mm", @"h:mm tt", @"dd/mm/yyyy HH:mm:ss tt", @"mm/dd/yyyy hh:mm:ss tt" };

            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    master.Organization_ID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    master.Branch_ID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}
            //if (Session[SessionKeyItems.LoginUserID] != null)
            //{
            //    master.UsersProfile_ID = Convert.ToInt32(Session[SessionKeyItems.LoginUserID]);
            //}

            master.Organization_ID = CookieHandler.OrganizationId;
            master.Branch_ID = CookieHandler.BranchId;
            master.UsersProfile_ID = CookieHandler.LoginUserId;

            try
            {
                if (id > 0)
                {
                    // Excluded the working of Shift change from this edit screen

                    //if (Shift != ddlShiftId)
                    //{
                    //    var shiftData = _attendanceCconnection.GetShiftById(Shift);
                    //    var checkoutDatetime = DateTime.TryParseExact(shiftData.ShiftTimeTo.ToString("h:mm tt"), formats, CultureInfo.CurrentCulture, DateTimeStyles.None, out AttDate);
                    //    if (checkoutDatetime)
                    //    {
                    //        _attendanceCconnection.UpdateAttendanceCheckout(master.Organization_ID, master.Branch_ID, master.UsersProfile_ID, AttDate);
                    //    }

                    //    master.AttendanceDate = AttDate;
                    //    master.CreatedDate = BusinessManager.DateTimeNow();
                    //    master.Remarks = "Attendance Master";
                    //    master.ShiftType_ID = ddlShiftId;
                    //    for (int i = 0; i < guardsId.Count(); i++)
                    //    {
                    //        List<AttendanceDetailDTO> detailsList = new List<AttendanceDetailDTO>();
                    //        AttendanceDetailDTO detail = new AttendanceDetailDTO();
                    //        detail.AssignmentType_ID = Assignment[i];
                    //        detail.AttendanceMaster_ID = master.AttendanceMaster_ID;
                    //        detail.AttendanceStatus_ID = Status[i];
                    //        detail.CashDaily = cashDaily[i];
                    //        detail.CashOT = cashOT[i];
                    //        detail.Clients_ID = clients[i];
                    //        detail.Guards_ID = guardsId[i];
                    //        detail.OTHours = hoursOT[i];
                    //        detail.RateDaily = rateDaily[i];
                    //        detail.RateOT = rateOT[i];
                    //        detail.Remarks = remarks[i];
                    //        if (checkIns[i] != null)
                    //        {
                    //            //https://stackoverflow.com/questions/45938786/parsing-am-pm-time-string-to-timespan found difficult - DEV link
                    //            var success = DateTime.TryParseExact(checkIns[i].ToString(), formats, CultureInfo.CurrentCulture, DateTimeStyles.None, out AttDate);
                    //            if (success)
                    //            {
                    //                detail.CheckInTime = AttDate.ToString();
                    //            }
                    //            else
                    //            {
                    //                detail.CheckInTime = null;
                    //            }
                    //        }
                    //        detail.HoursWorked = 0;
                    //        detailsList.Add(detail);
                    //        _attendanceCconnection.InsertAttendanceCheckInOutRecords(master, detailsList);
                    //    }
                    //}
                    //else
                    //{
                    //    for (int i = 0; i < guardsId.Count(); i++)
                    //    {
                    //        List<AttendanceDetailDTO> detailsList = new List<AttendanceDetailDTO>();
                    //        AttendanceDetailDTO detail = new AttendanceDetailDTO();
                    //        detail = _attendanceCconnection.AttendanceDetailGetById(attDetailIds[i]);
                    //        detail.AssignmentType_ID = Assignment[i];
                    //        detail.AttendanceMaster_ID = id;
                    //        detail.AttendanceStatus_ID = Status[i];
                    //        detail.CashDaily = cashDaily[i];
                    //        detail.CashOT = cashOT[i];
                    //        detail.Clients_ID = clients[i];
                    //        detail.Guards_ID = guardsId[i];
                    //        detail.OTHours = hoursOT[i];
                    //        detail.RateDaily = rateDaily[i];
                    //        detail.RateOT = rateOT[i];
                    //        if (checkIns[i] != null)
                    //        {
                    //            //https://stackoverflow.com/questions/45938786/parsing-am-pm-time-string-to-timespan found difficult - DEV link
                    //            var success = DateTime.TryParseExact(checkIns[i].ToString(), formats, CultureInfo.CurrentCulture, DateTimeStyles.None, out AttDate);
                    //            if (success)
                    //            {
                    //                detail.CheckInTime = AttDate.ToString();
                    //            }
                    //            else
                    //            {
                    //                detail.CheckInTime = null;
                    //            }
                    //        }
                    //        if (checkOuts[i] != null)
                    //        {
                    //            //https://stackoverflow.com/questions/45938786/parsing-am-pm-time-string-to-timespan found difficult - DEV link
                    //            var success = DateTime.TryParseExact(checkOuts[i].ToString(), formats, CultureInfo.CurrentCulture, DateTimeStyles.None, out AttDate);
                    //            if (success)
                    //            {
                    //                detail.CheckOutTime = AttDate.ToString();
                    //            }
                    //            else
                    //            {
                    //                detail.CheckOutTime = null;
                    //            }
                    //        }
                    //        detail.Remarks = remarks[i];
                    //        _attendanceCconnection.UpdateAttendanceDetail(detail);
                    //    }
                    //}

                    for (int i = 0; i < guardsId.Count(); i++)
                    {
                        List<AttendanceDetailDTO> detailsList = new List<AttendanceDetailDTO>();
                        AttendanceDetailDTO detail = new AttendanceDetailDTO();
                        detail = _attendanceCconnection.AttendanceDetailGetById(attDetailIds[i]);
                        detail.AssignmentType_ID = Assignment[i];
                        detail.AttendanceMaster_ID = id;
                        detail.AttendanceStatus_ID = Status[i];
                        //detail.CashDaily = cashDaily[i];
                        detail.CashOT = cashOT[i];
                        detail.Clients_ID = clients[i];
                        detail.Guards_ID = guardsId[i];
                        detail.OTHours = hoursOT[i];
                        //detail.RateDaily = rateDaily[i];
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
                        //detail.CashDaily = cashDaily[i];
                        detail.CashOT = cashOT[i];
                        detail.Clients_ID = clients[i];
                        detail.Guards_ID = guardsId[i];
                        detail.OTHours = hoursOT[i];
                        //detail.RateDaily = rateDaily[i];
                        detail.RateOT = rateOT[i];
                        detail.Remarks = remarks[i];
                       // var checkdate = AttDate;

                        if (checkIns[i] != null)
                        {
                            //https://stackoverflow.com/questions/45938786/parsing-am-pm-time-string-to-timespan found difficult - DEV link
                            var success = DateTime.TryParseExact(checkIns[i].ToString(), formats, CultureInfo.CurrentCulture, DateTimeStyles.None, out AttDate);
                            if (success)
                            {
                                detail.CheckInTime = AttDate.ToString();
                                detail.CheckOutTime = checkOuts[i];
                            }
                            else
                            {
                                detail.CheckInTime = null;
                                detail.CheckOutTime = null;
                            }
                        }
                       
                        //if (checkIns[i] != null || checkOuts[i] != null)
                        //{
                        //    //https://stackoverflow.com/questions/45938786/parsing-am-pm-time-string-to-timespan found difficult - DEV link
                        //    var success = DateTime.TryParseExact(checkIns[i].ToString(), formats, CultureInfo.CurrentCulture, DateTimeStyles.None, out AttDate);
                        //     var  checks = DateTime.TryParseExact(checkOuts[i].ToString(), formats, CultureInfo.CurrentCulture, DateTimeStyles.None, out AttDate);

                        //    if (success)
                        //    {
                        //        detail.CheckInTime = AttDate.ToString();

                        //    }
                        //    else
                        //    {
                        //        detail.CheckInTime = null;

                        //    }
                        //    if (checks)
                        //    {
                        //        detail.CheckOutTime = AttDate.ToString();

                        //    }
                        //    else
                        //    {
                        //        detail.CheckOutTime = null;

                        //    }


                        //}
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

        public ActionResult BindReplacement(int id,int shift,DateTime date)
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
            var replacement = _uow.AbsentGuardsForReplacementRepository.GetFromProc("AbsentGuardsForReplacement " + OrganizationID + "," + BranchID+","+id).ToList();
            var guard = _uow.ReplacementAvailableGuardsRepository.GetFromProc("ReplacementAvailableGuards " +shift+","+ OrganizationID + "," + BranchID+",'"+date+"'");
            List<SelectListItem> guardList = new SelectList(guard, "Guards_ID", "GuardName").ToList();
            ViewBag.Guards = guardList;
            return View(replacement);
        }
        public string SaveReplacement(List<int> attDetailID, List<int> ReplacedGuard_ID, List<string> WalkingGuard,List<decimal> CashPaid,List<decimal> CashPaidAgree,List<string> ReMaraks)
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
                        else{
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
            try
            {
                int clientLocationShiftTypeId = 0;
                int clientID = 0;
                int ClientsLocationId = 0;
                if (dto.DisplayId != null)
                {
                    string[] l2 = dto.DisplayId.Split('-');
                    clientID = Convert.ToInt32(l2[0].ToString());
                    clientLocationShiftTypeId = Convert.ToInt32(l2[1].ToString());
                    ClientsLocationId = Convert.ToInt32(l2[2].ToString());
                }
                dto.ShiftiTypeID = clientLocationShiftTypeId;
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
                //var report = _uow.AttendanceReportRepository.GetFromProc("AttendanceReport '" + dto.FromDate + "','" + dto.ToDate + "'," + dto.ShiftiTypeID +","+dto.AssignmentTypeID+","+OrganizationID +","+BranchID).ToList();
                var report = _connection.GetAttendanceReport(dto.FromDate, dto.ToDate, dto.ShiftiTypeID, OrganizationID, BranchID,clientID);
                return View(report);
            }
            catch 
            {
                throw;
            }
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

            //var shiftType = _uow.ShiftTypeRepository.Get().Where(a=>a.ShiftType_ID !=(int)EnumShiftTypes.Both); // Old Code Usman
            var shiftType = _uow.ShiftTypeRepository.Get(); // New Code Usman
            List<SelectListItem> shiftTypeList = new SelectList(shiftType, "ShiftType_ID", "Title").ToList();
            ViewBag.ShiftTypes = shiftTypeList;
            var shiftTypeAll = _uow.ShiftTypeRepository.Get();
            List<SelectListItem> shiftTypeListAll = new SelectList(shiftTypeAll, "ShiftType_ID", "Title").ToList();
            ViewBag.ShiftTypesAll = shiftTypeListAll;
            var assignmentType = _uow.AssignmentTypeRepository.Get();
            List<SelectListItem> assignmentTypeList = new SelectList(assignmentType, "AssignmentTypeId", "Title").ToList();
            ViewBag.AssignmentType = assignmentTypeList;
            var clientLocationwithShift = _connection.GetSP_ScheduleDropdown(BranchID, OrganizationID);
            ViewBag.ClientLocationWithShift = new SelectList(clientLocationwithShift, "DisplayId", "DispalyTitle");
        }

        public ActionResult CheckInOutList()
        {
            return View();
        }

        public ActionResult BindCheckInOutList()
        {
            //int OrganizationID = 0;
            //int BranchID = 0;
            //int UsersProfileID = 0;
            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    OrganizationID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    BranchID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}
            //if (Session[SessionKeyItems.LoginUserID] != null)
            //{
            //    UsersProfileID = Convert.ToInt32(Session[SessionKeyItems.LoginUserID]);
            //}
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            int UsersProfileID = Convert.ToInt32(CookieHandler.LoginUserId);
            var attendaneList = _attendanceCconnection.GetAttendanceMastersAndDetails(OrganizationID, BranchID, UsersProfileID);
            return View(attendaneList);
        }

        public ActionResult MarkAttendanceCheckInOut()
        {
            //if (Session[SessionKeyItems.Guards_ID] != null)
            if (CookieHandler.Guards_ID > 0)
            {
                double currentLat = 0;// 31.642390;
                double currentLon = 0;// 74.821220;

                if (Session["lat"]!=null)
                {
                    double.TryParse(Session["lat"].ToString(), out currentLat);
                    double.TryParse(Session["lon"].ToString(), out currentLon);

                }
                ValidateGuardAttendanceLocationDTO clientLocation = new ValidateGuardAttendanceLocationDTO();
                using (AdminRepository r = new AdminRepository())
                {
                    int guarid = 0;
                    //int.TryParse(Session[SessionKeyItems.Guards_ID].ToString(), out guarid);
                    int.TryParse(CookieHandler.Guards_ID.ToString(), out guarid);
                    clientLocation = r.ValidateGuardAttendanceLocation(guarid);

                    if (clientLocation != null)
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

                        currentLat = Math.Round(currentLat, 6);
                        currentLon = Math.Round(currentLon, 6);

                        clientLocation.Latitude = Math.Round(clientLocation.Latitude, 6);

                        clientLocation.Longitude = Math.Round(clientLocation.Longitude, 6);


                      
                        var distance = GeoHelper.CalculateDistance((double)clientLocation.Latitude, (double)clientLocation.Longitude, currentLat, currentLon);
                        

                        var isInside = distance <= clientLocation.DistanceInMeters; // Check if within 1 km
                        gg.isInside = isInside;
                        gg.DistanceInMeters=Math.Round(distance,2);

                        gg.loc = "Your current loc is: " + currentLat + "," + currentLon + " Client location:" + clientLocation.Latitude + "," + clientLocation.Longitude
                      +   " Distance diffrence is: "  + distance + " meters";

                        TempData["UserGeoLocation"] = gg;

                    }
                    else
                    {
                        TempData["NoShiftDEfined"] = "There is no shift assigned to you. Please contact the admin.";
                    }

                   


                }

            }


            List<AttendanceMasterDTO> attMaster = new List<AttendanceMasterDTO>();
            DateTime todayDate = DateTime.Today;
            //int OrganizationID = 0;
            //int BranchID = 0;
            //int UsersProfileID = 0;
            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    OrganizationID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    BranchID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}
            //if (Session[SessionKeyItems.LoginUserID] != null)
            //{
            //    UsersProfileID = Convert.ToInt32(Session[SessionKeyItems.LoginUserID]);
            //}
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            int UsersProfileID = Convert.ToInt32(CookieHandler.LoginUserId);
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
            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    attMaster.Organization_ID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    attMaster.Branch_ID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}
            //if (Session[SessionKeyItems.LoginUserID] != null)
            //{
            //    attMaster.UsersProfile_ID = Convert.ToInt32(Session[SessionKeyItems.LoginUserID]);
            //}
            attMaster.Organization_ID = CookieHandler.OrganizationId;
            attMaster.Branch_ID = CookieHandler.BranchId;
            attMaster.UsersProfile_ID = CookieHandler.LoginUserId;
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
                    attDetail.LocationIP = Request.UserHostAddress;
                    //attDetail.CheckInTime = todayDatetime.ToString("hh:mm tt");
                    attDetail.CheckInTime = todayDatetime.ToString();
                    attDetail.HoursWorked = 0;
                    string lat = string.Empty;
                    string lon = string.Empty;
                    if (Session["lat"] != null)
                    {
                        lat = Convert.ToString(Session["lat"]);
                    }
                    if (Session["lon"] != null)
                    {
                        lon = Convert.ToString(Session["lon"]);
                    }
                    attDetail.Latitude = lat;
                    attDetail.Longitude = lon;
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
            //int OrganizationID = 0;
            //int BranchID = 0;
            //int UsersProfileID = 0;
            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    OrganizationID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    BranchID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}
            //if (Session[SessionKeyItems.LoginUserID] != null)
            //{
            //    UsersProfileID = Convert.ToInt32(Session[SessionKeyItems.LoginUserID]);
            //}

            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            int UsersProfileID = Convert.ToInt32(CookieHandler.LoginUserId);

            var attendaneList = _attendanceCconnection.GetAttendanceMastersAndDetails(OrganizationID, BranchID, UsersProfileID);
           // var attendaneList = _connection.GetAttendanceMastersAndDetails(OrganizationID, BranchID, UsersProfileID);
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
        public ActionResult AttendanceListForClients()
        {
            //int OrganizationID = 0;            
            //int UserProfileId = 0;
            int ClientsID = 0;
            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    OrganizationID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            //if (Session[SessionKeyItems.LoginUserID] != null)
            //{
            //    UserProfileId = Convert.ToInt32(Session[SessionKeyItems.LoginUserID]);
            //}
            int OrganizationID = CookieHandler.OrganizationId;            
            int UserProfileId = Convert.ToInt32(CookieHandler.LoginUserId);
            var clientDetail = _connection.GetClientDetailfromUserProfileId(UserProfileId).FirstOrDefault();
            ClientsID = Convert.ToInt32(clientDetail.Clients_ID);
            var lst = _attendanceCconnection.GetAttendanceDetailsForClients(OrganizationID, clientDetail.Branch_ID, ClientsID);
            return View(lst);
        }

    }
}