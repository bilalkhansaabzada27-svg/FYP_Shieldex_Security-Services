
using SSS.Common;
using SSS.Repo;
using SSS.Repo.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SSS.WebUI.Security;
namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageLeavePolicyController : Controller
    {


        // GET: ManageLeavePolicy

        MyRepository _connection = new MyRepository();
        public ActionResult Index()
        {
            var list = _connection.GetLeavePolicy().ToList();
            return View(list);
        }

        public ActionResult Create(int id = 0)
        {
           
            if (id > 0)
            {
                var obj = _connection.GetLeavePolicy().Where(a => a.LeavePolicyId == id).FirstOrDefault();

                return View(obj);
            }
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(LeavePolicy leavePolicy)
        {

            int OrganizationId = CookieHandler.OrganizationId;

            leavePolicy.OrganizationId = OrganizationId;

            if (leavePolicy.LeavePolicyId > 0)
            {
                _connection.UpdateLeavePolicy(leavePolicy);
            }
            else
            {
                _connection.InsertLeavePolicy(leavePolicy);
            }

            return RedirectToAction("Index");



        }

       
    }
}