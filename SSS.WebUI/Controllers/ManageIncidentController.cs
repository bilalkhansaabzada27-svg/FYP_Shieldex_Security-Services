using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SSS.WebUI.Controllers
{
    public class ManageIncidentController : Controller
    {
        // GET: ManageIncident
        public ActionResult IncidentSheet()
        {
            return View();
        }
    }
}