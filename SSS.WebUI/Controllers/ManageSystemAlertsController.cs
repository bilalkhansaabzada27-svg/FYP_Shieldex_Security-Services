using SSS.Common;
using SSS.EF;
using SSS.Repo;
using SSS.Repo.Model;
using SSS.Repository.Implementation;
using SSS.WebUI.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageSystemAlertsController : Controller
    {
        // GET: ManageSystemAlerts/MySystemAlerts
        int CreatedByUserId = 0;
        int Guards_ID = 0;

        MyRepository _connection = new MyRepository();
        private readonly UnitOfWork _uow = new UnitOfWork();
        public ActionResult Index()
        {
            CreatedByUserId = Convert.ToInt32(CookieHandler.LoginUserId);
            int OrganizationId = CookieHandler.OrganizationId;
            int BranchId = CookieHandler.BranchId;
            var list = _connection.GetSysAlerts(CreatedByUserId,OrganizationId,BranchId).Where(a=>a.Clients_ID==0);
            return View(list);
        }

        public ActionResult MySystemAlerts()
        {

            Guards_ID = CookieHandler.Guards_ID;
            long ClientID = CookieHandler.ClientId;
            if (ClientID > 0)
            {
                var newclientmessages = _connection.MySystemAlertsforclients(ClientID).Where(a => a.Clients_ID != 0).ToList();
                return View(newclientmessages);
            }
            //var list = _connection.MySystemAlerts(Guards_ID).Where(a => a.Clients_ID == 0).ToList();
            var list = _connection.GetGuardMessges(Guards_ID);

            return View(list);

        }

        public ActionResult Create(int id = 0)
        {

            CreatedByUserId = Convert.ToInt32(CookieHandler.LoginUserId);

            BindDropDown();
            if (id > 0)
            {
                var obj = _connection.GetSystemAlertsList(CreatedByUserId).Where(a => a.AlertID == id).FirstOrDefault();
                return View(obj);
            }
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(GetSystemAlerts systemalerts)
        {
            BindDropDown();
            systemalerts.AlertDateTime = DateTime.Now;          
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            int LoginUserID = Convert.ToInt32(CookieHandler.LoginUserId);
            systemalerts.BranchID = BranchID;
            systemalerts.OrganizationID = OrganizationID;
            systemalerts.CreatedByUserId = LoginUserID;

            var guards = _connection.GetAllGuards().Where(a=>a.Organization_ID==OrganizationID && a.Branch_ID == BranchID);
            if (systemalerts.GuardsType_ID == -1) // "Send to all" option
            {
                foreach (var item in guards)
                {
                    GetSystemAlerts getSystem = new GetSystemAlerts();
                    getSystem.AlertDateTime = DateTime.Now;                    
                    getSystem.BranchID = BranchID;
                    getSystem.OrganizationID = OrganizationID;
                    getSystem.CreatedByUserId = LoginUserID;
                    getSystem.GuardID = item.Guards_ID;
                    getSystem.GuardsType_ID = item.GuardsType_ID;
                    getSystem.AlertMessage = systemalerts.AlertMessage;
                    _connection.InsertSystemAlerts(getSystem);
                }
            }
            else
            {
                if (systemalerts.AlertID > 0)
                {
                    _connection.UpdateSystemAlerts(systemalerts);
                }
                else
                {
                    _connection.InsertSystemAlerts(systemalerts);
                }
            }

            return RedirectToAction("Index");
        }

        public ActionResult GetGuardsByType(int guardsType = 0)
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

            var guards = _uow.GuardDropDownRepository.GetFromProc("GuardDropDownWithGuardType " + OrganizationID + "," + BranchID + "," + guardsType);

            return Json(guards, JsonRequestBehavior.AllowGet);

        }
        public ActionResult GetGuardsByTypeV2(int GuardsType_ID)
        {
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            long ClientID = CookieHandler.ClientId;

            // Fetch the list of guards based on the GuardsType_ID
            var guards = _connection.GuardsScheduleWithCLients(OrganizationID, BranchID, ClientID, GuardsType_ID)
                .Select(g => new SelectListItem
                {
                    Value = g.Guards_ID.ToString(),
                    Text = g.GuardName
                }).ToList();

            return Json(guards, JsonRequestBehavior.AllowGet);

        }
        public ActionResult ClientMessagesIndex()
        {
            CreatedByUserId = Convert.ToInt32(CookieHandler.LoginUserId);
            int OrganizationId = CookieHandler.OrganizationId;
            int BranchId = CookieHandler.BranchId;
            var list = _connection.GetSysAlertsSentToClients(CreatedByUserId, OrganizationId, BranchId);
            return View(list);
        }
        [HttpGet]
        public ActionResult SendClientMessages(int id = 0)
        {

            CreatedByUserId = Convert.ToInt32(CookieHandler.LoginUserId);

            BindDropDown();
            if (id > 0)
            {
                var obj = _connection.GetSystemAlertsList(CreatedByUserId).Where(a => a.AlertID == id).FirstOrDefault();
                return View(obj);
            }
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult SendClientMessages(GetSystemAlerts systemalerts)
        {
            BindDropDown();
            systemalerts.AlertDateTime = DateTime.Now;
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            int GuardID = CookieHandler.Guards_ID;
            int LoginUserID = Convert.ToInt32(CookieHandler.LoginUserId);
            systemalerts.BranchID = BranchID;
            systemalerts.OrganizationID = OrganizationID;
            systemalerts.CreatedByUserId = LoginUserID;
            systemalerts.GuardID = GuardID;

            var guards = _connection.GetGuardDetailbyIds(GuardID);
            systemalerts.GuardsType_ID = guards.GuardsType_ID;
                if (systemalerts.AlertID > 0)
                {
                    _connection.UpdateSystemAlertsV2(systemalerts);
                }
                else
                {
                    _connection.InsertSystemAlertsV2(systemalerts);
                }
            return RedirectToAction("ClientMessagesIndex");
        }
        private void BindDropDown()
        {
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            long ClientID = CookieHandler.ClientId;
            long GuardID = CookieHandler.Guards_ID;

            var type = _uow.GuardsTypeRepository.Get();
            List<SelectListItem> typeList = new SelectList(type, "GuardsType_ID", "TypeTitle").ToList();
            ViewBag.GuardType = typeList;
            var guard = _uow.GuardDropDownRepository.GetFromProc("GuardDropDown " + OrganizationID + "," + BranchID);

            List<SelectListItem> guardList = new SelectList(guard, "Guards_ID", "GuardName").ToList();
            ViewBag.Guards = guardList;

            var GuardTypebyID = _connection.GetGuardsTypeByID().ToList();
            ViewBag.GuardTypebyID = new SelectList(GuardTypebyID, "GuardsType_ID", "TypeTitle");

            //var gaurdslists = _connection.GuardsScheduleWithCLients(OrganizationID, BranchID, ClientID).ToList();
            //List<SelectListItem> scheduleguardList = new SelectList(gaurdslists, "Guards_ID", "GuardName").ToList();
            //ViewBag.ScheduleGuards = scheduleguardList;

            var guardstypes = _connection.GetGuardsTypeTitlesWithIds().ToList();
            List<SelectListItem> guardstitleswithids = new SelectList(guardstypes, "GuardsType_ID", "TypeTitle").ToList();
            ViewBag.GuardsTypeTitles = guardstitleswithids;

            var clientsdropdown = _connection.GetClientDropdownForClientMessages(OrganizationID, BranchID, GuardID).ToList();
            List<SelectListItem> clients = new SelectList(clientsdropdown, "Clients_ID", "Title").ToList();
            ViewBag.simpleclientsdropdown = clients;
        }
    }
}