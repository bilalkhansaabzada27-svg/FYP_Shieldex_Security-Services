using SSS.Common;
using SSS.Repo;
using SSS.Repo.AdminDTO;
using SSS.Repo.Model;
using SSS.Repository.Implementation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SSS.WebUI.Security;
namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageLeaveController : Controller
    {
        private readonly UnitOfWork _uow = new UnitOfWork();
       
        MyRepository _connection = new MyRepository();
        public ActionResult Index(int id=0)
        {
            SP_funeral_leave leavesList = new SP_funeral_leave();

            //var guard = _GuardsRepo.GetGuardByUsersProfileId(loginUserId);
            leavesList = _connection.GetSP_Funeral_Leaves(id);
            return View(leavesList);
         
        }

        public ActionResult create()
        {
            return View();
        }
        public ActionResult statementsheet(string Guard = "", string ClientName="")
        {
            SP_funeral_leave obj = new SP_funeral_leave();
            obj.GuardName = Guard;
            obj.Client = ClientName;

            return View(obj);
        }
        public ActionResult uniformvocher()
        {
            return View();
        }
        public ActionResult EmployeeViolationNotice(int id = 0)
        {
            var violationLst = _connection.GetEmployeeViolation().Where(x => x.EmployeeViolationID == id).FirstOrDefault();
            return View(violationLst);
        }
        public ActionResult GuardsLeave()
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
            var lst = _connection.GetGuardLeavesList(BranchID , OrganizationID);
            return View(lst);
        }

        public ActionResult LeaveStatus(int leaveId = 0)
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
            BindDropdown();
            if (leaveId > 0)
            {
                var obj = _connection.GetGuardLeavesList(BranchID , OrganizationID).Where(a => a.GuardsLeave_ID == leaveId).FirstOrDefault();
                return View(obj);
            }
            return View();
        }
        [HttpPost]
        public ActionResult LeaveStatus(GuardsLeaveWithDetails guardsLeave)
        {
            int LeaveStatusId = guardsLeave.LeaveStatusId;
            int guardsLeaveID = Convert.ToInt32(guardsLeave.GuardsLeave_ID);
            string remarks = guardsLeave.Remarks;
            if (guardsLeave.GuardsLeave_ID > 0)
            {
                _connection.UpdateLeaveStatus(LeaveStatusId , guardsLeaveID , remarks);
            }
                return RedirectToAction("GuardsLeave");
        }

        public void BindDropdown()
        {
            var statusleave = _connection.ChangeStatusDropDown().ToList();
            ViewBag.StatusLeave = new SelectList(statusleave, "LeaveStatusId", "Title");
        }
    }
}