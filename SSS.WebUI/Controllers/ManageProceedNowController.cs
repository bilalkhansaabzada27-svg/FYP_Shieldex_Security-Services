using SSS.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SSS.Repo;
using SSS.Common;
using SSS.WebUI.Security;
namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageProceedNowController : Controller
    {
        MyRepository _connection = new MyRepository();
        private readonly SSS_DBEntities storeDb = new SSS_DBEntities();
        // GET: ManageProceedNow       
        public ActionResult Index()
        {
            BindDropdown();
            return View();
        }
        public ActionResult Locations()
        {
            BindLocations();
            return View();
        }
        public void BindDropdown()
        {
            int UserTypeId = (int)EnumUserTypes.Organization;
            var orgList = _connection.GetAllOrganizationsList(UserTypeId);
            ViewBag.OrganizationsList = new SelectList(orgList, "UsersProfile_ID", "UserName");
        }
        public void BindLocations()
        {
            long OrgId = CookieHandler.OrganizationId;
            var locList = _connection.GetAllLocationsList(OrgId);
            ViewBag.LocationsList = new SelectList(locList, "UsersProfile_ID", "UserName");
        }
        public ActionResult GetLocationsByOrg(long orgId)
        {
            CookieHandler.OrganizationId = Convert.ToInt32(orgId);

            // Check if the session value is set
            if (CookieHandler.OrganizationId > 0)
            {
                orgId = Convert.ToInt64(CookieHandler.OrganizationId);
                var locList = _connection.GetAllLocationsList(orgId);
                var locations = locList.Select(x => new SelectListItem
                {
                    Value = x.UsersProfile_ID.ToString(),
                    Text = x.UserName
                }).ToList();
                return Json(locations, JsonRequestBehavior.AllowGet);
            }
            return Json(new List<SelectListItem>(), JsonRequestBehavior.AllowGet);
        }


        public ActionResult LocationsSession(int id = 0)
        {
            if (id > 0)
            {
                CookieHandler.BranchId = id;
                var listOfBranch = storeDb.UsersProfileLocationID(id).FirstOrDefault();
                if (listOfBranch != null)
                {
                    //Session[SessionKeyItems.SelectedBranch] = listOfBranch.UserName;
                    CookieHandler.SelectedBranch = listOfBranch.UserName;
                }
            }

            return RedirectToAction("Index", "ManageOrganization");
        }
        [HttpPost]
        public ActionResult SetPopupShown()
        {
            Session[SessionKeyItems.PopupShown] = false;
            return Json(new { success = true });
        }
    }
}