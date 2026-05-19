using SSS.Common;
using SSS.EF;
using SSS.Repo;
using SSS.Repo.Model;
using System;
using System.Collections.Generic;
using System.IdentityModel.Metadata;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SSS.WebUI.Security;
namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageGuardsByShiftsController : Controller
    {
        // GET: ManageGuardsByShifts
        MyRepository _connection = new MyRepository();
        public ActionResult Index(string ClientID)
        {
            BindDropDown();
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

            //var list = _connection.GetGurdsDetailtoClient(OrganizationID,BranchID,ClientID);
            int clientID = 0;
            if (ClientID != null)
            {
                string[] l2 = ClientID.Split('-');
                clientID = Convert.ToInt32(l2[0].ToString());
            }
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
            List<GuardForClient> Guardlst = new List<GuardForClient>();
            Guardlst = _connection.GetGurdsDetailtoClient(OrganizationID, BranchID, clientID).Where(a => a.Clients_ID == clientID).ToList();

            return View(Guardlst);
        }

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

            var clientLocationwithShift = _connection.GetSP_ScheduleDropdown(BranchID, OrganizationID);
            ViewBag.ClientLocationWithShift = new SelectList(clientLocationwithShift, "DisplayId", "DispalyTitle");
        }


        [HttpGet]
        public ActionResult FilterGuards(string ClientID)
        {
            int clientID = 0;
            if(ClientID != null)
            {
                string[] l2 = ClientID.Split('-');
                clientID = Convert.ToInt32(l2[0].ToString());
            }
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

            List<GuardForClient> Guardlst = new List<GuardForClient>();
            Guardlst = _connection.GetGurdsDetailtoClient(OrganizationID, BranchID, clientID).Where(a => a.Clients_ID == clientID).ToList();

            return View(Guardlst);
        }
    }
}