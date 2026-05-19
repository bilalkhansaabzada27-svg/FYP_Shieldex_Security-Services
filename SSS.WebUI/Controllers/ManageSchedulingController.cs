using SSS.Common;
using SSS.Common.DTO;
using SSS.EF;
using SSS.Repo;
using SSS.Repo.Model;
using SSS.Repository.Implementation;
using SSS.WebUI.Security;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageSchedulingController : Controller
    {
        //  private MyRepository _myrepo = new MyRepository();
        private readonly UnitOfWork _uow = new UnitOfWork();
        private readonly SSS_DBEntities storeDB = new SSS_DBEntities();
        private MyRepository _connection = new MyRepository();
        // GET: ManageScheduling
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
            var schedule = _uow.ScheduledMasterAndDetailListRepository.GetFromProc("ScheduledMasterAndDetailList " + OrganizationID + "," + BranchID).ToList();
            Session.Remove(SessionKeyItems.BindSchGuard);
            Session.Remove(SessionKeyItems.BindFindGuards);
            return View(schedule);
        }
        public ActionResult Crud(int id = 0)
        {
            ScheduleDTO dto = new ScheduleDTO();



            dto.ClientDateFrom = BusinessManager.DateTimeNow().ToString(BusinessManager.GenralDateForamt());
            dto.ClientDateTo = BusinessManager.DateTimeNow().AddDays(30).ToString(BusinessManager.GenralDateForamt());
            dto.GuardDateFrom = BusinessManager.DateTimeNow().ToString(BusinessManager.GenralDateForamt());
            dto.GuardDateTo = BusinessManager.DateTimeNow().AddDays(30).ToString(BusinessManager.GenralDateForamt());
            if (id > 0)
            {

                SSS.Repo.AdminRepository rep = new SSS.Repo.AdminRepository();

                SSS.Repo.AdminDTO.ScheduleMaster master = new SSS.Repo.AdminDTO.ScheduleMaster();
                master = rep.GetScheduleMasterById(id);


                // var master = _uow.ScheduleMasterRepository.GetByID(id);
                dto.ClientDateFrom = master.DateFrom.ToString(BusinessManager.GenralDateForamt()); ;
                dto.ClientDateTo = master.DateTo.ToString(BusinessManager.GenralDateForamt()); ;
                dto.ClientShiftsTypeId = master.ShiftsTypeId;
                dto.Clients_ID = master.ClientId;
                dto.ClientsLocationId = master.ClientsLocationId;
                dto.Remarks = master.Remarks;
                dto.ScheduleMasterID = master.ScheduleMasterId;
                dto.OrganizationID = master.OrganizationID;
                dto.BranchID = master.BranchID;
                dto.CreatedBy = master.CreatedBy;
                dto.CreatedDate = master.CreatedDate;
                // GetScheduleMasterById



                var detail = _uow.ScheduleDetailRepository.Get().Where(a => a.ScheduleMasterId == master.ScheduleMasterId).ToList();
                var dtoDetail = detail.FirstOrDefault();
                dto.GuardDateFrom = dtoDetail.DateFrom.ToString(BusinessManager.GenralDateForamt()); ;
                dto.GuardDateTo = dtoDetail.DateTo.ToString(BusinessManager.GenralDateForamt()); ;
                dto.GuardShiftsTypeId = dtoDetail.ShiftTypeId;
                List<ScheduleGuardDTO> dtoList = new List<ScheduleGuardDTO>();
                foreach (var item in detail)
                {
                    ScheduleGuardDTO singleDto = new ScheduleGuardDTO();
                    singleDto.AssignmentTypeId = item.AssignmentTypeId;
                    singleDto.DateFrom = item.DateFrom;
                    singleDto.DateTo = item.DateTo;
                    var guards = _uow.GuardRepository.GetByID(item.GuardId);
                    singleDto.GuardCode = guards.GuardCode;
                    singleDto.GuardName = guards.GuardName;
                    singleDto.GuardShiftsTypeId = item.ShiftTypeId;
                    singleDto.Guard_Id = item.GuardId;
                    singleDto.FatherName = guards.FatherName;
                    singleDto.Phone = guards.Phone;
                    singleDto.Photo = guards.Photo;
                    dtoList.Add(singleDto);
                }
                if (dtoList != null)
                {
                    Session[SessionKeyItems.BindSchGuard] = dtoList;
                }
            }
            BindDropDown();
            return View(dto);
        }
        [HttpPost]
        public ActionResult Crud(ScheduleDTO dto)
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

            dto.Clients_ID = clientID;
            dto.ClientShiftsTypeId = clientLocationShiftTypeId;
            dto.ClientsLocationId = ClientsLocationId;
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            int LoginUserID = Convert.ToInt32(CookieHandler.LoginUserId);
            string result = string.Empty;

            bool isError = false;

            SSS.Repo.AdminDTO.ScheduleMaster master = new SSS.Repo.AdminDTO.ScheduleMaster();
            ScheduleDetail detail = new ScheduleDetail();
            master.ClientsLocationId = dto.ClientsLocationId;
            master.Remarks = dto.Remarks;

            master.ClientId = dto.Clients_ID;
            master.DateFrom = Convert.ToDateTime(dto.ClientDateFrom);
            master.DateTo = Convert.ToDateTime(dto.ClientDateTo);
            master.Remarks = dto.Remarks;
            master.ShiftsTypeId = dto.ClientShiftsTypeId;
            master.ScheduleMasterId = dto.ScheduleMasterID;
            master.OrganizationID = dto.OrganizationID;
            master.BranchID = dto.BranchID;
            master.CreatedBy = dto.CreatedBy;
            master.CreatedDate = dto.CreatedDate;

            var ShiftDetails = _connection.ClientShiftsTypeById(clientLocationShiftTypeId);
            double currentShiftDuration = 0;
            if (ShiftDetails != null && ShiftDetails.ShiftEndTime.HasValue && ShiftDetails.ShiftStartTime.HasValue)
            {
                currentShiftDuration = (ShiftDetails.ShiftEndTime.Value - ShiftDetails.ShiftStartTime.Value).TotalHours;
            }
            else
            {
                return Json(new { status = "error", message = "Shift times are not properly defined for this client." });
            }

            List<ScheduleGuardDTO> docList = Session[SessionKeyItems.BindSchGuard] as List<ScheduleGuardDTO>;
            if (docList == null || !docList.Any())
            {
                return Json(new { status = "error", message = "Please select at least one guard to schedule." });
            }

            if (dto.ScheduleMasterID > 0)
            {
                SSS.Repo.AdminRepository rep = new SSS.Repo.AdminRepository();
                rep.UpdateScheduleMaster(master);
                var detailDelete = _uow.ScheduleDetailRepository.Get().Where(a => a.ScheduleMasterId == master.ScheduleMasterId).ToList();
                foreach (var del in detailDelete)
                {
                    _uow.ScheduleDetailRepository.Delete(del.ScheduleDetailId);
                    _uow.Save();
                }
            }
            else
            {
                if (dto.Clients_ID > 0)
                {
                    var exist = _uow.ScheduleMasterRepository.Get().Where(a => a.ClientId == dto.Clients_ID && a.DateFrom >= Convert.ToDateTime(dto.ClientDateFrom) && a.DateTo <= Convert.ToDateTime(dto.ClientDateTo)).FirstOrDefault();
                    if (exist != null)
                    {
                        return Json(new
                        {
                            status = "error",
                            message = "Scheduling Already Exist"
                        });
                    }
                }
                master.CreatedDate = BusinessManager.DateTimeNow();
                master.BranchID = BranchID;
                master.OrganizationID = OrganizationID;
                master.CreatedBy = LoginUserID;

                SSS.Repo.AdminRepository rep = new SSS.Repo.AdminRepository();
                master.ScheduleMasterId = rep.InsertScheduleMaster(master);
            }

            foreach (var item in docList)
            {
                try
                {
                    // Check for existing schedules for the selected guard
                    //var guardSchedules = _uow.ScheduleDetailRepository.Get()
                    //    .Where(s => s.GuardId == item.Guard_Id &&
                    //                s.DateFrom <= Convert.ToDateTime(dto.ClientDateTo) &&
                    //                s.DateTo >= Convert.ToDateTime(dto.ClientDateFrom)) // Check for overlapping schedules
                    //    .ToList();

                    //// If any overlapping schedules are found, return an error message with the details
                    //if (guardSchedules.Any())
                    //{
                    //    var existingSchedule = guardSchedules.First(); // Get the first existing schedule for message purposes
                    //    return Json(new
                    //    {
                    //        status = "error",
                    //        message = $"Guard {item.GuardName} already scheduled from {existingSchedule.DateFrom.ToString("dd MMM yyyy")} to {existingSchedule.DateTo.ToString("dd MMM yyyy")}."
                    //    });
                    //}
                    
                    // Proceed to create schedule details for the guard
                    detail.AssignmentTypeId = item.AssignmentTypeId;
                    detail.CreatedDate = BusinessManager.DateTimeNow();
                    detail.DateFrom = Convert.ToDateTime(dto.ClientDateFrom);
                    detail.DateTo = Convert.ToDateTime(dto.ClientDateTo);
                    detail.GuardId = item.Guard_Id;
                    detail.ScheduleMasterId = master.ScheduleMasterId;
                    detail.ShiftTypeId = clientLocationShiftTypeId;

                    _uow.ScheduleDetailRepository.Insert(detail);
                    _uow.Save();

                    // Notify the guard about the scheduling
                    SystemNotification notification = new SystemNotification
                    {
                        AssignedToUserId = Convert.ToInt32(item.Guard_Id),
                        CreateDateTime = DateTime.Now,
                        CreatedByUserId = LoginUserID,
                        BranchID = BranchID,
                        OrganizationID = OrganizationID,
                        NotificationType = "Scheduling Notification",
                        Message = $"You are scheduled to work from {dto.ClientDateFrom} to {dto.ClientDateTo}."
                    };
                    _connection.InsertSystemNotification(notification);
                }
                catch (Exception ex)
                {
                    result += $"Error scheduling {item.GuardName}: {ex.Message}<br>";
                    isError = true;
                }
            }
          
            if (string.IsNullOrEmpty(result))
            {
                return Json(new { status = "success", message = "Scheduling completed successfully." });
            }
            else
            {
                return Json(new { status = isError ? "error" : "info", message = result });
            }
        }





        // **************************************** OLD SCHEDULE CODE - 15 OCT - 2024
        //[HttpPost]
        //public string Crud(ScheduleDTO dto)
        //{
        //    int clientLocationShiftTypeId = 0;
        //    int clientID = 0;
        //    int ClientsLocationId = 0;
        //    if(dto.DisplayId != null)
        //    {
        //        string[] l2 = dto.DisplayId.Split('-');
        //        clientID = Convert.ToInt32(l2[0].ToString());
        //        clientLocationShiftTypeId = Convert.ToInt32(l2[1].ToString());
        //        ClientsLocationId = Convert.ToInt32(l2[2].ToString());
        //    }

        //    dto.Clients_ID = clientID;
        //    dto.ClientShiftsTypeId = clientLocationShiftTypeId;
        //    dto.ClientsLocationId = ClientsLocationId;
        //    int OrganizationID = CookieHandler.OrganizationId;
        //    int BranchID = CookieHandler.BranchId;
        //    int LoginUserID = Convert.ToInt32(CookieHandler.LoginUserId);
        //    string result = string.Empty;
        //    SSS.Repo.AdminDTO.ScheduleMaster master = new SSS.Repo.AdminDTO.ScheduleMaster();
        //    ScheduleDetail detail = new ScheduleDetail();
        //    master.ClientsLocationId = dto.ClientsLocationId;
        //    master.Remarks = dto.Remarks;

        //    master.ClientId = dto.Clients_ID;
        //    master.DateFrom =Convert.ToDateTime(dto.ClientDateFrom);
        //    master.DateTo =Convert.ToDateTime(dto.ClientDateTo);
        //    master.Remarks = dto.Remarks;
        //    master.ShiftsTypeId = dto.ClientShiftsTypeId;
        //    master.ScheduleMasterId = dto.ScheduleMasterID;
        //    master.OrganizationID = dto.OrganizationID;
        //    master.BranchID = dto.BranchID;
        //    master.CreatedBy = dto.CreatedBy;
        //    master.CreatedDate = dto.CreatedDate;
        //    if (dto.ScheduleMasterID > 0)
        //    {
        //        SSS.Repo.AdminRepository rep = new SSS.Repo.AdminRepository();
        //        rep.UpdateScheduleMaster(master);
        //        //_uow.ScheduleMasterRepository.Update(master);
        //        //_uow.Save();
        //        var detailDelete = _uow.ScheduleDetailRepository.Get().Where(a => a.ScheduleMasterId == master.ScheduleMasterId).ToList();
        //        foreach (var item in detailDelete)
        //        {
        //            _uow.ScheduleDetailRepository.Delete(item.ScheduleDetailId);
        //            _uow.Save();
        //        }
        //    }
        //    else
        //    {
        //        if (dto.Clients_ID > 0)
        //        {
        //            var exist = _uow.ScheduleMasterRepository.Get().Where(a => a.ClientId == dto.Clients_ID && a.DateFrom >= Convert.ToDateTime(dto.ClientDateFrom) && a.DateTo <= Convert.ToDateTime(dto.ClientDateTo)).FirstOrDefault();
        //            if (exist!=null)
        //            {
        //                return "Scheduling Already Exist";
        //            }
        //        }
        //        master.CreatedDate = BusinessManager.DateTimeNow();
        //        master.BranchID = BranchID;
        //        master.OrganizationID = OrganizationID;
        //        master.CreatedBy = LoginUserID;

        //        SSS.Repo.AdminRepository rep = new SSS.Repo.AdminRepository();

        //        // SSS.Repo.AdminDTO.ScheduleMaster master = new SSS.Repo.AdminDTO.ScheduleMaster();
        //        master.ScheduleMasterId=rep.InsertScheduleMaster(master);


        //        //_uow.ScheduleMasterRepository.Insert(master);
        //        //_uow.Save();
        //    }
        //    List<ScheduleGuardDTO> docList = new List<ScheduleGuardDTO>();
        //    if (Session[SessionKeyItems.BindSchGuard] != null)
        //    {
        //        docList = Session[SessionKeyItems.BindSchGuard] as List<ScheduleGuardDTO>;
        //    }
        //    foreach (var item in docList)
        //    {
        //        try
        //        {
        //            detail.AssignmentTypeId = item.AssignmentTypeId;
        //            detail.CreatedDate = BusinessManager.DateTimeNow();
        //            detail.DateFrom = Convert.ToDateTime(dto.ClientDateTo);
        //            detail.DateTo = Convert.ToDateTime(dto.ClientDateTo);
        //            detail.GuardId = item.Guard_Id;
        //            detail.ScheduleMasterId = master.ScheduleMasterId;
        //            //  detail.ShiftTypeId = item.GuardShiftsTypeId;  // clientLocationShiftTypeId
        //             detail.ShiftTypeId = clientLocationShiftTypeId;  // clientLocationShiftTypeId

        //            _uow.ScheduleDetailRepository.Insert(detail);
        //            _uow.Save();
        //        }
        //        catch (Exception ex)
        //        {

        //            result = ex.ToString();
        //        }

        //    }
        //    foreach (var sm in docList)
        //    {
        //        try
        //        {
        //            SystemNotification notification = new SystemNotification();
        //            notification.AssignedToUserId = Convert.ToInt32(sm.Guard_Id);
        //            notification.CreateDateTime = DateTime.Now;
        //            notification.CreatedByUserId = LoginUserID;
        //            notification.BranchID = BranchID;
        //            notification.OrganizationID = OrganizationID;
        //            notification.NotificationType = "Scheduling Notification";
        //            notification.Message = "You are scheduled to work from " + dto.ClientDateFrom + " to " + dto.ClientDateTo + ".";
        //            _connection.InsertSystemNotification(notification);
        //        }
        //        catch (Exception e)
        //        {
        //            result = e.ToString();
        //        }
        //    }
        //    return result;
        //}
        [HttpPost]
        public string BindFindGuard(ScheduleDTO dto)
        {
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            //var guard = _uow.FindAvailableGuardsRepository.GetFromProc("FindAvailableGuards " + OrganizationID + "," + BranchID + ",'" + dto.GuardDateFrom + "','" + dto.GuardDateTo + "'," + dto.GuardShiftsTypeId).ToList();
            string[] formats = { "MM/dd/yyyy", "MM-dd-yyyy" };
            //DateTime datefrom = Convert.ToDateTime(dto.GuardDateFrom);

            DateTime datefrom = DateTime.ParseExact(
                dto.GuardDateFrom.Trim(),
                formats,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None
            );




            DateTime dateto = DateTime.ParseExact(
                dto.GuardDateTo.Trim(),
                formats,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None
            );
            var guard = _connection.GetAvailableGuards(OrganizationID , BranchID, datefrom , dateto);
            SSS.Repo.Model.ScheduleViewModel model = new SSS.Repo.Model.ScheduleViewModel();
            model.guardModel = guard;
            model.guardDTO = dto;
            BindDropDown();
            Session[SessionKeyItems.BindFindGuards] = model;
            return "1";
        }
        public ActionResult BindFindGuardSession()
        {
            List<ScheduleGuardDTO> docList = new List<ScheduleGuardDTO>();
            SSS.Repo.Model.ScheduleViewModel schList = new SSS.Repo.Model.ScheduleViewModel();
            if (Session[SessionKeyItems.BindFindGuards] != null)
            {
                schList = Session[SessionKeyItems.BindFindGuards] as SSS.Repo.Model.ScheduleViewModel;
            }
            BindDropDown();
            return View(schList);
        }
        //bind session list of schedule guards if not null

        public ActionResult BindScheduleGuard()
        {
            List<ScheduleGuardDTO> docList = new List<ScheduleGuardDTO>();
            if (Session[SessionKeyItems.BindSchGuard] != null)
            {
                docList = Session[SessionKeyItems.BindSchGuard] as List<ScheduleGuardDTO>;
            }
            return View(docList);
        }

        //schedule in session
        public void AddToSchedule(long id, DateTime GuardDateFrom, DateTime GuardDateTo, int AssignmentTypeId, int ShiftTypeId)
        {
            List<ScheduleGuardDTO> docList = new List<ScheduleGuardDTO>();

            if (Session[SessionKeyItems.BindSchGuard] != null)
            {
                docList = Session[SessionKeyItems.BindSchGuard] as List<ScheduleGuardDTO>;

            }
            if (id > 0)
            {
                var exist = docList.Where(a => a.Guard_Id == id && a.GuardShiftsTypeId == ShiftTypeId && a.AssignmentTypeId == AssignmentTypeId).FirstOrDefault();
                if (exist != null)
                {
                    docList.Remove(exist);
                }
                ScheduleGuardDTO doc = new ScheduleGuardDTO();
                doc.Guard_Id = id;
                var guard = _uow.GuardRepository.GetByID(id);
                doc.GuardCode = guard.GuardCode;
                doc.FatherName = guard.FatherName;
                doc.Phone = guard.Phone;
                doc.Photo = guard.Photo;
                doc.GuardName = guard.GuardName;
                doc.GuardShiftsTypeId = ShiftTypeId;
                doc.DateFrom = GuardDateFrom;
                doc.DateTo = GuardDateTo;
                doc.AssignmentTypeId = AssignmentTypeId;
                docList.Add(doc);
                Session[SessionKeyItems.BindSchGuard] = docList;
                SSS.Repo.Model.ScheduleViewModel schList = new SSS.Repo.Model.ScheduleViewModel();
                if (Session[SessionKeyItems.BindFindGuards] != null)
                {
                    schList = Session[SessionKeyItems.BindFindGuards] as SSS.Repo.Model.ScheduleViewModel;
                }
                schList.guardModel.Remove(schList.guardModel.Single(a => a.Guards_ID == id));
                Session[SessionKeyItems.BindFindGuards] = schList;
            }
        }
        public void RemoveFromSchedule(long id)
        {
            List<ScheduleGuardDTO> schList = new List<ScheduleGuardDTO>();

            if (Session[SessionKeyItems.BindSchGuard] != null)
            {
                schList = Session[SessionKeyItems.BindSchGuard] as List<ScheduleGuardDTO>;
            }
            SSS.Repo.Model.ScheduleViewModel docList = new SSS.Repo.Model.ScheduleViewModel();
            if (Session[SessionKeyItems.BindFindGuards] != null)
            {
                docList = Session[SessionKeyItems.BindFindGuards] as SSS.Repo.Model.ScheduleViewModel;
            }
            var model = schList.Where(a => a.Guard_Id == id).FirstOrDefault();
            if (docList.guardModel != null)
            {
                var exist = docList.guardModel.Where(a => a.Guards_ID == id).FirstOrDefault();
                if (exist == null)
                {
                    FindAvailableGuards m = new FindAvailableGuards();
                    m.Guards_ID = model.Guard_Id;
                    m.GuardName = model.GuardName;
                    m.GuardCode = model.GuardCode;
                    m.Phone = model.Phone;
                    m.Photo = model.Photo;
                    m.FatherName = model.FatherName;
                    docList.guardModel.Add(m);
                    Session[SessionKeyItems.BindFindGuards] = docList;
                }
            }
            var removeGuard = schList.Where(a => a.Guard_Id == id).FirstOrDefault();
            if (removeGuard != null)
            {
                schList.Remove(removeGuard);
                Session[SessionKeyItems.BindSchGuard] = schList;
            }

        }
        public string UnScheduleGuard(int id, DateTime date)
        {
            List<ScheduleGuardDTO> schList = new List<ScheduleGuardDTO>();

            if (Session[SessionKeyItems.BindSchGuard] != null)
            {
                schList = Session[SessionKeyItems.BindSchGuard] as List<ScheduleGuardDTO>;
            }
            string result = string.Empty;
            var g = schList.Where(a => a.Guard_Id == id).FirstOrDefault();
            g.DateTo = date;
            schList.Remove(schList.Single(a => a.Guard_Id == id));
            schList.Add(g);
            Session[SessionKeyItems.BindSchGuard] = schList;
            return result;
        }
        public string Delete(int id = 0)
        {
            if (id > 0)
            {
                storeDB.ScheduleDelete(id);
            }
            return string.Empty;
        }
        //dropdown bind
        public void BindDropDown()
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
            //var clients = _uow.ClientContractClientDropDowsRepository.GetFromProc("ClientContractClientDropDows " + OrganizationID + "," + BranchID).ToList();


            SSS.Repo.MyRepository my = new SSS.Repo.MyRepository();
            var clients = my.GetClientContractDropdownDTOs(OrganizationID, BranchID).ToList();

            List<SelectListItem> clientsList = new SelectList(clients, "ClientsLocationId", "Title").ToList();
            //  ClientContractClientDropDowsV2

            ViewBag.Client = clientsList;
            var shiftType = my.getShiftTypes(OrganizationID, BranchID);
            // var shiftType = _uow.ShiftTypeRepository.Get();

            //   var shifttype2 = _myrepo.GetShiftTypeModel();
            List<SelectListItem> shiftTypeList = new SelectList(shiftType, "ShiftType_ID", "ShiftNameWithTiming").ToList();
            ViewBag.ShiftTypes = shiftTypeList;
            //var shiftTypeSch = _uow.ShiftTypeRepository.Get().Where(a=>a.ShiftType_ID != (byte)EnumShiftTypes.Both); // Old code Usman
            var shiftTypeSch = _uow.ShiftTypeRepository.Get(); // New code Usman
            List<SelectListItem> shiftTypeListSch = new SelectList(shiftTypeSch, "ShiftType_ID", "Title").ToList();
            ViewBag.ShiftTypesSch = shiftTypeListSch;
            var assignmentType = _uow.AssignmentTypeRepository.Get();
            List<SelectListItem> assignmentTypeList = new SelectList(assignmentType, "AssignmentTypeId", "Title").ToList();
            ViewBag.AssignmentTypes = assignmentTypeList;

            var clientScheduleDropdown = _connection.GetSP_ScheduleDropdown(BranchID, OrganizationID).ToList();
            ViewBag.ClientScheduleListwithShift = new SelectList(clientScheduleDropdown, "DisplayId", "DispalyTitle");

            var contractedclientScheduleDropdown = _connection.GetContractedClients(BranchID, OrganizationID).ToList();
            ViewBag.ContractedclientScheduleDropdown = new SelectList(contractedclientScheduleDropdown, "DisplayId", "DisplayTitle");
        }
        private void AssignPatrolsForSchedule(long scheduleMasterId, DateTime scheduleStartDate, DateTime scheduleEndDate, int clientLocationShiftId)
        {
            int loginUserID = Convert.ToInt32(CookieHandler.LoginUserId);
            var ShiftDetails = _connection.ClientShiftsTypeById(clientLocationShiftId);
            TimeSpan shiftStartTime = (TimeSpan)ShiftDetails.ShiftStartTime;
            TimeSpan shiftEndTime = (TimeSpan)ShiftDetails.ShiftEndTime;

            var guardList = _connection.GetGuardsByScheduleMasterId(scheduleMasterId);

            double totalShiftHours = (shiftEndTime - shiftStartTime).TotalHours;
            int patrolIntervalHours = 1; // Patrol is assigned every 1 hour

            for (DateTime currentDay = scheduleStartDate; currentDay <= scheduleEndDate; currentDay = currentDay.AddDays(1))
            {
                foreach (var guard in guardList)
                {
                    // Assign patrols for each guard during their shift
                    for (int hour = 0; hour < totalShiftHours; hour += patrolIntervalHours)
                    {
                        Patrol patrol = new Patrol
                        {
                            ClientId = Convert.ToInt32(guard.ClientID),
                            GuardID = Convert.ToInt32(guard.Guards_ID),
                            ClientLocationId = guard.ClientsLocationId,
                            ClientLocationShiftTypeId = clientLocationShiftId,
                            BranchId = guard.BranchID,
                            OrganizationId = guard.OrganizationID,
                            PatrolStartTime = shiftStartTime.Add(TimeSpan.FromHours(hour)),
                            PatrolEndTime = shiftStartTime.Add(TimeSpan.FromHours(hour + patrolIntervalHours)),
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now,
                            Location = "Assigned Patrol",
                            PatrolStatus = "Scheduled"
                        };

                        // Insert or update patrol record
                        if (patrol.PatrolID > 0)
                        {
                            _connection.UpdatePatrol(patrol);
                        }
                        else
                        {
                            _connection.InsertPatrol(patrol);
                        }

                        // Send notification to guard
                        SystemNotification notification = new SystemNotification
                        {
                            AssignedToUserId = Convert.ToInt32(guard.Guards_ID),
                            CreateDateTime = DateTime.Now,
                            CreatedByUserId = loginUserID,
                            BranchID = guard.BranchID,
                            OrganizationID = guard.OrganizationID,
                            NotificationType = "Patrol Assignment",
                            Message = $"You are assigned a patrol on {currentDay.ToShortDateString()} from {patrol.PatrolStartTime.ToString(@"hh\:mm")} to {patrol.PatrolEndTime.ToString(@"hh\:mm")}."
                        };
                        _connection.InsertSystemNotification(notification);
                    }
                }
            }
        }

    }
}