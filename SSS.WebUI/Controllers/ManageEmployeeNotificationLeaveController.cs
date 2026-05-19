using SSS.Common;
using SSS.Common.DTO;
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
    public class ManageEmployeeNotificationLeaveController : Controller
    {
        // GET: ManageEmployeeNotificationLeave
        private AttendanceMasterDetailRepository _GuardsRepo = new AttendanceMasterDetailRepository();
        public ActionResult EmployeeLeaveForm(int id = 0)
        {
            List<GuardLeaveDTO> leavesList = new List<GuardLeaveDTO>();
            //int loginUserId = 0;
            //int OrganizationID = 0;
            //int BranchID = 0;
            //if (Session[SessionKeyItems.LoginUserID] != null)
            //{
            //    loginUserId = Convert.ToInt32(Session[SessionKeyItems.LoginUserID]);
            //}
            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    OrganizationID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    BranchID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}
            //var guard = _GuardsRepo.GetGuardByUsersProfileId(loginUserId);
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            int loginUserId = Convert.ToInt32(CookieHandler.LoginUserId);
            leavesList = _GuardsRepo.GetGuardBookedLeaves(OrganizationID, BranchID, loginUserId);
            var selectedList = leavesList.Where(x => x.GuardsLeave_ID == id).FirstOrDefault();
            return View(selectedList);
            
        }
    }
}