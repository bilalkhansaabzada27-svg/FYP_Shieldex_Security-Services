using SSS.Common;
using SSS.Repo.Model;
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
    public class ManageviewpatrolsController : Controller
    {
        // GET: Manageviewpatrols
      
        MyRepository _connection = new MyRepository();
        public ActionResult Index()
        {
            BindDropdown();
            //var freshList = _connection.GetPatrolList().ToList();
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
        public ActionResult Create(Patrol patrol)
        {
            int guardID = 0;
            int clientID = 0;
            int branchId = 0;
            int organizationId = 0;
            int loginUserId = 0;
            string[] l2 = patrol.GuardIdShiftIdClientId.Split('-');
            guardID = Convert.ToInt32(l2[0].ToString());
            clientID = Convert.ToInt32(l2[1].ToString());
            patrol.ClientId = clientID;
            patrol.GuardID = guardID;
            patrol.UpdatedAt = DateTime.Now;
            patrol.Location = " ";
            if (patrol.PatrolID > 0)
            {
                _connection.UpdatePatrol(patrol);
            }
            else
            {
                _connection.InsertPatrol(patrol);
            }

            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    branchId = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}
            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    organizationId = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            //if (Session[SessionKeyItems.LoginUserID] != null)
            //{
            //    loginUserId = Convert.ToInt32(Session[SessionKeyItems.LoginUserID]);
            //}
             organizationId = CookieHandler.OrganizationId;
             branchId = CookieHandler.BranchId;
             loginUserId = Convert.ToInt32(CookieHandler.LoginUserId);
            SystemNotification notification = new SystemNotification();
            notification.AssignedToUserId = guardID;
            notification.CreateDateTime = DateTime.Now;
            notification.CreatedByUserId = loginUserId;
            notification.BranchID = branchId;
            notification.OrganizationID = organizationId;
            notification.NotificationType = "Patrol Assignment";
            notification.Message = "Patrol is assigned to you on " + patrol.CreatedAt.ToString("d") + " from " + patrol.PatrolStartTime.ToString("h:mm tt") + " to " + patrol.PatrolEndTime.ToString("h:mm tt") + ".";
            _connection.InsertSystemNotification(notification);
            return RedirectToAction("Index");
        }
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

        public ActionResult PatrolListforGuards()
        {
            int Guard_ID = CookieHandler.Guards_ID;
            //int BranchId = 0;
            //int OrganizationId = 0;
            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    BranchId = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}
            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    OrganizationId = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            int OrganizationId = CookieHandler.OrganizationId;
            int BranchId = CookieHandler.BranchId;
            var freshList = _connection.GetPatrolWithGuardInfoList(BranchId,OrganizationId).Where(a => a.GuardID == Guard_ID).ToList();
            return View(freshList);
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
            var fullList = _connection.GetPatrolListByClientID(null, null).Where(a => a.BranchId == BranchId && a.OrganizationId == OrganizationId).ToList();
            return View(fullList);
        }
        public ActionResult PatrolMovementView(int PatrolID = 0)
        {
            var lst = _connection.GetSP_PatrolWithMovementList(PatrolID);
            return View(lst);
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
            var ViolationCat = _connection.GetSp_GetGuardDropdownforPatrol(Branch_ID).ToList();
            ViewBag.ViolationCategory = new SelectList(ViolationCat, "Id", "GuardName");

            var clientScheduleDropdown = _connection.GetSP_ScheduleDropdown(Branch_ID, Org_ID).ToList();          
            ViewBag.ClientScheduleListwithShift = new SelectList(clientScheduleDropdown, "DisplayId", "DispalyTitle");
        }
    }
}