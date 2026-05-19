using SSS.Common;
using SSS.EF;
using SSS.Repo;
using SSS.Repo.Model;
using SSS.Repository.Implementation;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static SSS.WebUI.Controllers.MyLocationController;
using SSS.WebUI.Security;

namespace SSS.WebUI.Controllers
{
    [SessionExpire]
    public class ManageClientLocationShiftsController : Controller
    {
        // GET: ManageClientLocationShifts
        MyRepository _connection = new MyRepository();
        private readonly UnitOfWork _uow = new UnitOfWork();
        public ActionResult Index()
        {
            //int BranchID = 0;

            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    BranchID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}
            int BranchID = CookieHandler.BranchId;
            var list = _connection.GetShiftTypesList(BranchID).ToList();
            return View(list);
        
        }

        public ActionResult Create(int ClientLocationShiftID = 0)
        {
           
            var obj = new ClientsLocationShiftType();
            if (ClientLocationShiftID > 0)
            {
                obj = _connection.GetAllClientsLocationShiftType().FirstOrDefault(x => x.ClientsLocationShiftType_ID == ClientLocationShiftID);
                ViewBag.ClientLocationList = GetClientLocationsList(Convert.ToInt32(obj.Clients_ID));
            }
             Dropdown();
            return View(obj);
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(ClientsLocationShiftType shiftType)
        {
            Dropdown();
            //int clientID = 0;
            //clientID = Convert.ToInt32(l2[1].ToString());

            //shiftType.Clients_ID = clientID;
            if (shiftType.ClientsLocationShiftType_ID > 0)
            {
                _connection.UpdateClientsLocationShiftType(shiftType);
            }
            else
            {
                _connection.InsertClientsLocationShiftType(shiftType);
            }
            return RedirectToAction("Index");
        }
        private List<SelectListItem> GetClientLocationsList(int clientId)
        {
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;

            SSS.Repo.MyRepository my = new SSS.Repo.MyRepository();
            var clients = my.GetClientLocationDropdown(OrganizationID, BranchID).ToList();
            clients = clients.Where(w => w.Clients_ID == clientId).ToList();
            return clients.Select(c => new SelectListItem { Value = c.ClientsLocationId.ToString(), Text = c.Title }).ToList();
        }

        public ActionResult GetClientLocations(int clientId)
        {
            var clientsList = GetClientLocationsList(clientId);
            return Json(clientsList, JsonRequestBehavior.AllowGet);
        }

        //public void BindDropdown()
        //{

        //    var Client = _connection.GetClientsList().ToList();
        //    ViewBag.Clientlst = new SelectList(Client, "Clients_ID", "Title");
        //}

        //public ActionResult GetClientLocations(int clientId)
        //{
        //    //using (IDbConnection db = new SqlConnection(_connectionString))
        //    //{
        //    //    string sqlQuery = "SELECT ClientsLocationId, LocationName FROM ClientLocations WHERE Clients_ID = @ClientId";
        //    //    var locations = db.Query<ClientLocation>(sqlQuery, new { ClientId = clientId }).ToList();
        //    //    return Json(locations, JsonRequestBehavior.AllowGet);
        //    //}

        //    //int BranchID = 0;
        //    //int OrganizationID = 0;
        //    //if (Session[SessionKeyItems.BranchID] != null)
        //    //{
        //    //    BranchID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
        //    //}
        //    //if (Session[SessionKeyItems.OrganizationID] != null)
        //    //{
        //    //    OrganizationID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
        //    //}
        //    int OrganizationID = CookieHandler.OrganizationId;
        //    int BranchID = CookieHandler.BranchId;
        //    var lst = _uow.ClientDropDownRepository.GetFromProc("ClientDropDown " + OrganizationID + "," + BranchID).ToList();


        //    if (CookieHandler.ClientId > 0)
        //    {
        //        int clientid = 0;
        //        int.TryParse(CookieHandler.ClientId.ToString(), out clientid);
        //        lst = lst.Where(w => w.Clients_ID == clientid).ToList();
        //    }



        //    SSS.Repo.MyRepository my = new SSS.Repo.MyRepository();
        //    var clients = my.GetClientLocationDropdown(OrganizationID, BranchID).ToList();
        //    clients= clients.Where(w=>w.Clients_ID==clientId).ToList();

        //    List<SelectListItem> clientsList = new SelectList(clients, "ClientsLocationId", "Title").ToList();
        //   // ViewBag.Client = clientsList;

        //    return Json(clientsList, JsonRequestBehavior.AllowGet);

        //}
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
            var lst = _uow.ClientDropDownRepository.GetFromProc("ClientDropDown " + OrganizationID + "," + BranchID).ToList();


            if (CookieHandler.ClientId > 0)
            {
                int clientid = 0;
                int.TryParse(CookieHandler.ClientId.ToString(), out clientid);
                lst = lst.Where(w => w.Clients_ID == clientid).ToList();
            }


            ViewBag.ClientList = new SelectList(lst, "Clients_ID", "Title");
            SSS.Repo.MyRepository my = new SSS.Repo.MyRepository();
            var clients = my.GetClientLocationDropdown(OrganizationID, BranchID).ToList();
            List<SelectListItem> clientsList=new List<SelectListItem>();// = new SelectList(clients, "ClientsLocationId", "Title").ToList();
            ViewBag.Client = clientsList;
        }
        private ActionResult ClientlocationforEdit(long clientId)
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
            var lst = _uow.ClientDropDownRepository.GetFromProc("ClientDropDown " + OrganizationID + "," + BranchID).ToList();


            if (CookieHandler.ClientId > 0)
            {
                int clientid = 0;
                int.TryParse(CookieHandler.ClientId.ToString(), out clientid);
                lst = lst.Where(w => w.Clients_ID == clientid).ToList();
            }



            SSS.Repo.MyRepository my = new SSS.Repo.MyRepository();
            var clients = my.GetClientLocationDropdown(OrganizationID, BranchID).ToList();
            clients = clients.Where(w => w.Clients_ID == clientId).ToList();

            List<SelectListItem> clientsList = new SelectList(clients, "ClientsLocationId", "Title").ToList();
            // ViewBag.Client = clientsList;

            return Json(clientsList, JsonRequestBehavior.AllowGet);
        }
    }
}