using SSS.Common;
using SSS.Repo;
using SSS.Repo.Model;
using SSS.WebUI.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManagePatrolController : Controller
    {
        // GET: ManagePatrol
        MyRepository _connection = new MyRepository();
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Bind()
        {
            BindDropdown();

            int OrganizationId = CookieHandler.OrganizationId;
            int BranchId = CookieHandler.BranchId;
            var freshList = _connection.GetPatrolWithGuardInfoList(BranchId, OrganizationId).ToList();
            return View(freshList);
        }
        public ActionResult Create(int PatrolID = 0)
        {
            Dropdown();
            BindDropdown();
            if (PatrolID > 0)
            {
                var lst = _connection.GetPatrolList().Where(x => x.PatrolID == PatrolID).FirstOrDefault();
                return View(lst);
            }
            return View();
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(Patrol patrol, DateTime? DateTo, DateTime? DateFrom)
        {
            try
            {
                int clientID = 0;
                int clientLocationID = 0;
                int clientLocationShiftID = 0;
                int branchId = 0;
                int organizationId = 0;
                int loginUserId = 0;
                if (patrol.DisplayId != null)
                {
                    string[] l2 = patrol.DisplayId.Split('-');
                    clientID = Convert.ToInt32(l2[0]);
                    clientLocationShiftID = Convert.ToInt32(l2[1]);
                    clientLocationID = Convert.ToInt32(l2[2]);
                }
                branchId = Convert.ToInt32(CookieHandler.BranchId);
                organizationId = Convert.ToInt32(CookieHandler.OrganizationId);
                loginUserId = Convert.ToInt32(CookieHandler.LoginUserId);
                var ShiftDetails = _connection.ClientShiftsTypeById(clientLocationShiftID);
                var GuardList = _connection.GetGuardsByScheduleClient(clientID);

                double ShiftDuration = 0;
                if (ShiftDetails != null && ShiftDetails.ShiftEndTime.HasValue && ShiftDetails.ShiftStartTime.HasValue)
                {
                    ShiftDuration = (ShiftDetails.ShiftEndTime.Value - ShiftDetails.ShiftStartTime.Value).TotalHours;
                }

                int patrolsPerShift = Convert.ToInt32(ShiftDuration); // As specified, patrols per shift
                int hoursPerPatrol = 1; // Patrols assigned every hour

                var exist = _connection.CheckExistanceOfPatrol(organizationId , branchId, (DateTime)DateFrom , (DateTime)DateTo);
                if (exist.Count>0)
                {
                    return Json(new { success = false, message = "Patrol already exists for the selected date range." });
                }

                for (DateTime date = DateFrom.Value; date <= DateTo.Value; date = date.AddDays(1))
                {
                    TimeSpan currentTime = ShiftDetails.ShiftStartTime.Value;
                    TimeSpan shiftEndTime = ShiftDetails.ShiftEndTime.Value;

                    while (currentTime < shiftEndTime)
                    {
                        for (int i = 0; i < patrolsPerShift; i++)
                        {
                            TimeSpan patrolStartTime = currentTime.Add(TimeSpan.FromHours(i * hoursPerPatrol));
                            TimeSpan patrolEndTime = patrolStartTime.Add(TimeSpan.FromHours(hoursPerPatrol));

                            if (patrolEndTime > shiftEndTime)
                            {
                                patrolEndTime = shiftEndTime;
                            }

                            foreach (var guard in GuardList)
                            {
                                patrol.CreatedAt = date;
                                patrol.ClientId = clientID;
                                patrol.GuardID = guard.GuardId;
                                patrol.ClientLocationId = clientLocationID;
                                patrol.ClientLocationShiftTypeId = clientLocationShiftID;
                                patrol.BranchId = branchId;
                                patrol.OrganizationId = organizationId;
                                patrol.UpdatedAt = DateTime.Now;
                                patrol.Location = " ";
                                patrol.PatrolStartTime = patrolStartTime;
                                patrol.PatrolEndTime = patrolEndTime;

                                if (patrol.PatrolID > 0)
                                {
                                    _connection.UpdatePatrol(patrol);
                                }
                                else
                                {
                                    _connection.InsertPatrol(patrol);
                                }

                                SystemNotification notification = new SystemNotification
                                {
                                    AssignedToUserId = guard.GuardId,
                                    CreateDateTime = DateTime.Now,
                                    CreatedByUserId = loginUserId,
                                    BranchID = branchId,
                                    OrganizationID = organizationId,
                                    NotificationType = "Patrol Assignment",
                                    Message = $"Patrol is assigned to you on {date:d} from {date.Date.Add(patrolStartTime):hh:mm tt} to {date.Date.Add(patrolEndTime):hh:mm tt}."
                                };

                                _connection.InsertSystemNotification(notification);
                            }
                        }

                        currentTime = currentTime.Add(TimeSpan.FromHours(ShiftDuration));
                    }
                }

                return Json(new { success = true});
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        //[HttpPost]
        //[ValidateInput(false)]
        //public ActionResult Create(Patrol patrol, DateTime? DateTo, DateTime? DateFrom)
        //{
        //    try
        //    {
        //        int clientID = 0;
        //        int clientLocationID = 0;
        //        int clientLocationShiftID = 0;
        //        int branchId = 0;
        //        int organizationId = 0;
        //        int loginUserId = 0;
        //        if (patrol.DisplayId != null)
        //        {
        //            string[] l2 = patrol.DisplayId.Split('-');
        //            clientID = Convert.ToInt32(l2[0].ToString());
        //            clientLocationShiftID = Convert.ToInt32(l2[1].ToString());
        //            clientLocationID = Convert.ToInt32(l2[2].ToString());
        //        }

        //        branchId = Convert.ToInt32(CookieHandler.BranchId);

        //        organizationId = Convert.ToInt32(CookieHandler.OrganizationId);

        //        loginUserId = Convert.ToInt32(CookieHandler.LoginUserId);

        //        var ShiftDetails = _connection.ClientShiftsTypeById(clientLocationShiftID);

        //        var GuardList = _connection.GetGuardsByScheduleClient(clientID);
        //        for (DateTime date = (DateTime)DateFrom; date <= DateTo; date = date.AddDays(1))
        //        {
        //            foreach (var guards in GuardList)
        //            {
        //                patrol.CreatedAt = date;
        //                patrol.ClientId = clientID;
        //                patrol.GuardID = guards.GuardId;
        //                patrol.ClientLocationId = clientLocationID;
        //                patrol.ClientLocationShiftTypeId = clientLocationShiftID;
        //                patrol.BranchId = branchId;
        //                patrol.OrganizationId = organizationId;
        //                patrol.UpdatedAt = DateTime.Now;
        //                patrol.Location = " ";
        //                patrol.PatrolStartTime = (TimeSpan)ShiftDetails.ShiftStartTime;
        //                patrol.PatrolEndTime = (TimeSpan)ShiftDetails.ShiftEndTime;
        //                if (patrol.PatrolID > 0)
        //                {
        //                    _connection.UpdatePatrol(patrol);
        //                }
        //                else
        //                {
        //                    _connection.InsertPatrol(patrol);
        //                }
        //                SystemNotification notification = new SystemNotification();
        //                notification.AssignedToUserId = guards.GuardId;
        //                notification.CreateDateTime = DateTime.Now;
        //                notification.CreatedByUserId = loginUserId;
        //                notification.BranchID = branchId;
        //                notification.OrganizationID = organizationId;
        //                notification.NotificationType = "Patrol Assignment";
        //                notification.Message = "Patrol is assigned to you on " + patrol.CreatedAt.ToString("d") + " from " + new DateTime().Add(patrol.PatrolStartTime).ToString("hh:mm tt") + " to " + new DateTime().Add(patrol.PatrolEndTime).ToString("hh:mm tt") + ".";
        //                _connection.InsertSystemNotification(notification);
        //            }
        //        }

        //        return RedirectToAction("Index");
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}
        public ActionResult PatrolMovements(int PatrolID = 0, int istart = 0)
        {
            if (istart == 1)
            {
                using (MyRepository r = new MyRepository())
                {
                    r.UpdatePatorlStatus(Convert.ToInt32(PatrolID), "Started");
                }
            }
            TempData["istart"] = istart;
            var lst = _connection.GetPatrolList().Where(x => x.PatrolID == PatrolID).FirstOrDefault();
            if (lst != null)
            {
                return View(lst);
            }
            return RedirectToAction("PatrolMovements");
        }
        [HttpPost]
        public ActionResult PatrolMovements(Patrol patrol, int PatrolID, decimal? txtlat, decimal? txtlon, string stop, string Cancel)
        {
            if (txtlat == null)
            {
                return RedirectToAction("PatrolListforGuards", "ManagePatrol");

            }
            PatrolMovement obj = new PatrolMovement();

            obj.PatrolID = patrol.PatrolID;
            obj.Remarks = patrol.Remarks;
            obj.Timestamp = DateTime.Now;
            obj.GuardID = patrol.GuardID;
            obj.Latitude = (decimal)txtlat;
            obj.Longitude = (decimal)txtlon; ;
            _connection.InsertPatrolMovement(obj);
            if (!string.IsNullOrEmpty(stop))
            {
                using (MyRepository r = new MyRepository())
                {
                    r.UpdatePatorlStatus(Convert.ToInt32(obj.PatrolID), "Completed");
                }
                // write a code that will change status to completed
                return RedirectToAction("PatrolListforGuards", "ManagePatrol");

            }

            if (!string.IsNullOrEmpty(Cancel))
            {
                using (MyRepository r = new MyRepository())
                {
                    r.UpdatePatorlStatus(Convert.ToInt32(obj.PatrolID), "Cancel");
                }
                return RedirectToAction("PatrolListforGuards", "ManagePatrol");

            }
            return RedirectToAction("PatrolMovements", "ManagePatrol", new { PatrolID = obj.PatrolID, istart = 1 });

        }
        public ActionResult FilteredPatrols(string displayId)
        {
            int clientID = 0;
            int ClientLocationShiftTypeID = 0;
            if (displayId != null && displayId.Contains("-"))
            {
                string[] l2 = displayId.Split('-');
                clientID = Convert.ToInt32(l2[0].ToString());
                ClientLocationShiftTypeID = Convert.ToInt32(l2[1].ToString());
                var lst = _connection.GetPatrolListByClientID(clientID, ClientLocationShiftTypeID);
                return View(lst);
            }
            int OrganizationId = CookieHandler.OrganizationId;
            int BranchId = CookieHandler.BranchId;
            var fullList = _connection.GetPatrolListByClientID(null, null).Where(a=>a.BranchId == BranchId && a.OrganizationId == OrganizationId).ToList();
            return View(fullList);
        }
        public ActionResult PatrolListforGuards()
        {
            int Guard_ID = CookieHandler.Guards_ID;
            int OrganizationId = CookieHandler.OrganizationId;
            int BranchId = CookieHandler.BranchId;
            var freshList = _connection.GetPatrolWithGuardInfoList(BranchId, OrganizationId).Where(a => a.GuardID == Guard_ID).ToList();
            return View(freshList);
        }
        public ActionResult PatrolMovementView(int PatrolID = 0)
        {
            var lst = _connection.GetSP_PatrolWithMovementList(PatrolID);
            return View(lst);
        }
        public JsonResult GetScheduleDates(string displayId = "")
        {
            long clientID = 0;
            if (displayId != null && displayId.Contains("-"))
            {
                string[] l2 = displayId.Split('-');
                clientID = Convert.ToInt32(l2[0].ToString());
            }
            var schedule = _connection.GetScheduleDatesByClientId(clientID);
            if (schedule == null)
            {
                return Json(new
                {
                    DateFrom = DateTime.Now.ToString("dd-MM-yyyy"),
                    DateTo = DateTime.Now.ToString("dd-MM-yyyy")
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                DateFrom = schedule.DateFrom.ToString("dd-MM-yyyy"),
                DateTo = schedule.DateTo.ToString("dd-MM-yyyy")
            }, JsonRequestBehavior.AllowGet);
        }
        public void Dropdown()
        {
            var catStatus = _connection.GetPatrolStatusList().ToList();
            ViewBag.StatusCategory = new SelectList(catStatus, "PartorlStatusTitle", "PartorlStatusTitle");
        }
        public void BindDropdown()
        {
            int Branch_ID = CookieHandler.BranchId;
            int Org_ID = CookieHandler.OrganizationId;

            //var ViolationCat = _connection.GetSP_GuardViolations(Branch_ID).ToList();
            //var ViolationCat = _connection.GetSp_GetGuardDropdownforPatrol(Branch_ID).ToList();
            //ViewBag.ViolationCategory = new SelectList(ViolationCat, "Id", "GuardName");

            var clientScheduleDropdown = _connection.GetSP_ScheduleDropdown(Branch_ID, Org_ID).ToList();
            ViewBag.ClientScheduleListwithShift = new SelectList(clientScheduleDropdown, "DisplayId", "DispalyTitle");

            var lst = _connection.GetSP_ScheduleDropdown(Branch_ID, Org_ID);
            ViewBag.ClientDropdown = new SelectList(lst, "DisplayId", "DispalyTitle");

            var scheduledClients = _connection.sp_ScheduledClient(Branch_ID, Org_ID);
            ViewBag.ScheduledClients = new SelectList(scheduledClients, "DisplayId", "DisplayTitle");
        }
    }
}