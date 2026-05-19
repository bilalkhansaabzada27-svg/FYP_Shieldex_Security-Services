using SSS.Common;
using SSS.Repo;
using SSS.Repo.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SSS.WebUI.Security;
namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageSystemNotificationController : Controller
    {
        MyRepository _connection = new MyRepository();
        public ActionResult Index()
        {
            int usertypeID = CookieHandler.LoginUserTypeID;
            int guardId = CookieHandler.Guards_ID;
            long userid = CookieHandler.LoginUserId;
            
            if (usertypeID == 1)
            {
                var list = _connection.GetSystemNotification().ToList();
                return View(list);
            }
            else if(usertypeID == 4) // GUARD Notifications
            {
                var list = _connection.GetSystemNotification().Where(a => a.AssignedToUserId == guardId || a.AssignedToUserId == userid).ToList();
                return View(list);
            }
            else
            {                
                // var list = _connection.SystemNotification().Where(a => a.AssignedToUserId == UserID).ToList();
                var list = _connection.GetSystemNotification().Where(a => a.AssignedToUserId == userid).ToList();
                return View(list);
            }
        }
         
        public ActionResult Create(int id = 0)
        {
            Dropdown();
            if (id > 0)
            {
                var obj = _connection.SystemNotification().Where(a => a.SystemNotificationID == id).FirstOrDefault();
                return View(obj);
            }
            return View();
        }
        [HttpPost]
        public ActionResult Create(SystemNotification systemnotification)
     {
            //int createdByUserId = 0;
            //int OrganizationId = 0;
            //int BranchId = 0;
            //if (Session[SessionKeyItems.LoginUserID] != null)
            //{
            //    createdByUserId = Convert.ToInt32(Session[SessionKeyItems.LoginUserID]);
            //}
            //if(Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    OrganizationId = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    BranchId = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}
            int OrganizationId = CookieHandler.OrganizationId;
            int BranchId = CookieHandler.BranchId;
            int createdByUserId = Convert.ToInt32(CookieHandler.LoginUserId);
            systemnotification.OrganizationID = OrganizationId;
            systemnotification.BranchID = BranchId;
            systemnotification.CreatedByUserId = createdByUserId;
            systemnotification.CreateDateTime = DateTime.Now;

            if (systemnotification.SystemNotificationID > 0)
            {
                _connection.UpdateSystemNotification(systemnotification);
            }
            else
            {
                _connection.InsertSystemNotification(systemnotification);
            }

            return RedirectToAction("Index");
        }
        public void Dropdown()
        {
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            long ClientID = CookieHandler.ClientId;
            long userid = CookieHandler.LoginUserId;
         
            var UserList = _connection.GetUsersProfileList().Where(a=>a.UsersProfile_ID!=userid).ToList();
            ViewBag.UserListDropdown = new SelectList(UserList , "UsersProfile_ID" , "UserName");

            var gaurdslists = _connection.GuardsScheduleWithCLientsV2(OrganizationID, BranchID, ClientID).ToList();
            List<SelectListItem> scheduleguardList = new SelectList(gaurdslists, "UsersProfile_ID", "GuardName").ToList();
            ViewBag.ScheduleGuards = scheduleguardList;
        }
    }
}