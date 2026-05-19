using SSS.Common;
using SSS.Repo;
using SSS.WebUI.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SSS.WebUI.Controllers
{
    public class ManageMyClientLocationController : Controller
    {
        // GET: ManageMyClientLocation
        MyRepository __connection = new MyRepository();
        public ActionResult Index()
        {
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;            
            int clientID = 0;

            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    OrganizationID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    BranchID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}            
            var clientList = __connection.GetClientsList().ToList();
            foreach(var client in clientList)
            {
                clientID = Convert.ToInt32(client.Clients_ID);
            }
            var list = __connection.GetClientsLocations(OrganizationID, BranchID, clientID).ToList();
            return View(list);
        }
    }
}