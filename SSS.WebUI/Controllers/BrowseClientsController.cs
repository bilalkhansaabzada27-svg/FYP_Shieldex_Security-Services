using SSS.Repo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SSS.Common;


namespace SSS.WebUI.Controllers
{
    public class BrowseClientsController : Controller
    {
        MyRepository _connection = new MyRepository();
        // GET: BrowseClients
        public ActionResult Index()
        {
            //int BranchID = 0;
            //int OrganizationID = 0;
            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    BranchID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}
            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    OrganizationID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}

            var list = _connection.GetClientsList().Take(4);
            return View(list);
        }
    }
}