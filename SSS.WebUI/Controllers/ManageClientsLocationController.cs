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
    public class ManageClientsLocationController : Controller
    {
        private readonly UnitOfWork _uow = new UnitOfWork();

        // GET: ManageClientsLocation
        [HttpGet]
        public ActionResult Index()
        {
            int clientid = 0;
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            MyRepository _connection = new MyRepository();

            var lst = _connection.GetClientsLocationsList(OrganizationID,BranchID);
            if (CookieHandler.ClientId > 0)
            {
                int.TryParse(CookieHandler.ClientId.ToString(), out clientid);
                lst = lst.Where(w => w.Clients_ID == clientid);
            }
            lst = lst.OrderByDescending(w => w.ClientsLocationId);
            return View(lst);
        }
        public ActionResult Create(int ClientsLocationId = 0, string Source = "")
        {
            MyRepository _connection = new MyRepository();
            if (!string.IsNullOrEmpty(Source))
            {
                ViewBag.Source = Source;
            }
            SSS.Repo.Model.ClientsLocations m = new ClientsLocations();
            m.PoliceStationId = 0;
           
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            Dropdown();
            if (ClientsLocationId > 0)
            {
               m = _connection.GetClientsLocationsList(OrganizationID, BranchID).Where(c => c.ClientsLocationId == ClientsLocationId).FirstOrDefault();
                return View(m);
            }
            else
            {
                m.OrganizationID = OrganizationID;
                m.BranchID = BranchID;
            }
            return View(m);
        }
        [HttpPost]
        public ActionResult Create(ClientsLocations model,string Source = "")
        {
            MyRepository _connection = new MyRepository();


            if (model.ClientsLocationId > 0)
            {
              _connection.UpsertClientsLocation(model);
            }
            else
            {
                _connection.UpsertClientsLocation(model);
            }
            if(Source == "client")
            {
                return RedirectToAction("ClientLocationsForClient", "ClientDashboard");
            }
            return RedirectToAction("Index", "ManageClientsLocation", new { msg="msg"});
        }
        public void Dropdown()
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
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            //   var lst = _connection.GetClientsList();

            var lst = _uow.ClientDropDownRepository.GetFromProc("ClientDropDown " + OrganizationID + "," + BranchID).ToList();


            if (CookieHandler.ClientId > 0)
            {
                int clientid = 0;
                int.TryParse(CookieHandler.ClientId.ToString(), out clientid);
                lst = lst.Where(w => w.Clients_ID == clientid).ToList();
            }


            ViewBag.ClientList = new SelectList(lst, "Clients_ID", "Title");
            MyRepository _connection = new MyRepository();
            var policeStationList = _connection.GetPoliceStationList().ToList();
            ViewBag.PoliceStationsList = new SelectList(policeStationList, "PoliceStationsId" , "Name");
        }
    }
}