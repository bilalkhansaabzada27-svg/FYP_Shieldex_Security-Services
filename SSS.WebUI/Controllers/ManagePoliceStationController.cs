using SSS.Common;
using SSS.Repo.Model;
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
    public class ManagePoliceStationController : Controller
    {
        // GET: ManagePoliceStation
        MyRepository _connection = new MyRepository();
        public ActionResult Index()
        {
            var list = _connection.GetPoliceStationList().ToList();
            return View(list);
        }

        public ActionResult Create(int id = 0)
        {
         //   BindDropdown();

            if (id > 0)
            {
                var obj = _connection.GetPoliceStationList().Where(a => a.PoliceStationsId == id).FirstOrDefault();

                return View(obj);
            }
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(PoliceStation policestation)
        {
            int OrganizationID = CookieHandler.OrganizationId;
            policestation.OrganizationId = OrganizationID;
            //  BindDropdown();
            if (policestation.PoliceStationsId > 0)
            {
                _connection.UpdatePoliceStation(policestation);
            }
            else
            {
                _connection.InsertPoliceStation(policestation);
            }

            return RedirectToAction("Index");
        }


      
    }
}