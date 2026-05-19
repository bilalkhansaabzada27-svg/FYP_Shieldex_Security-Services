using SSS.Common;
using SSS.EF;
using SSS.Repo;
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
    public class ManageViewGuardsController : Controller
    {
        // GET: ManageViewGuards
        private readonly UnitOfWork _uow = new UnitOfWork();
        private readonly SSS_DBEntities storeDb = new SSS_DBEntities();
        private AttendanceMasterDetailRepository _GuardsRepo = new AttendanceMasterDetailRepository();
        MyRepository __connection = new MyRepository();
      
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Bind()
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
            var guards = _uow.GuardsListRepository.GetFromProc("GuardsList " + OrganizationID + "," + BranchID);
            Session.Remove("GuardEducationList");
            Session.Remove("GuardAttachmentList");



            return View(guards);
        }
    }
}