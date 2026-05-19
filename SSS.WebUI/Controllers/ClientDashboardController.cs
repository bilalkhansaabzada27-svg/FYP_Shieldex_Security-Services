using Microsoft.Ajax.Utilities;
using SSS.Repo;
using SSS.Repo.AdminDTO;
using SSS.Repo.Model;
using SSS.WebUI.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SSS.WebUI.Controllers
{
    public class ClientDashboardController : Controller
    {
        // GET: ClientDashboard
        MyRepository _connection = new MyRepository();
        public ActionResult Index()
        {
            List<ScheduleDetailGuardAndClientDTO> schedualList = new List<ScheduleDetailGuardAndClientDTO>();

            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            int ClientId = CookieHandler.ClientId;

            schedualList = _connection.GetScheduleGuardDetailForClient(OrganizationID, BranchID, ClientId);

            schedualList = schedualList.DistinctBy(w => w.ScheduleDetailId).ToList();
            return View(schedualList);
        }

        public ActionResult GuardsAttendance()
        {
            List<GuardAttendanceForClientDTO> attendanceList = new List<GuardAttendanceForClientDTO>();
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            int ClientId = CookieHandler.ClientId;

            attendanceList = _connection.GetGuardsAttendanceForClient(OrganizationID, BranchID, ClientId);
            //attendanceList = attendanceList.DistinctBy(w => w.Guards_ID).ToList();

            return View(attendanceList);
        }
        public ActionResult ClientLocationsForClient()
        {
            List<ClientLocationsForClient> clientLocList = new List<ClientLocationsForClient>();
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            int ClientId = CookieHandler.ClientId;

            clientLocList = _connection.GetClientLocationsForClient(OrganizationID, BranchID, ClientId);
            //clientLocList = clientLocList.DistinctBy(w => w.Guards_ID).ToList();

            return View(clientLocList);
        }

    }
}