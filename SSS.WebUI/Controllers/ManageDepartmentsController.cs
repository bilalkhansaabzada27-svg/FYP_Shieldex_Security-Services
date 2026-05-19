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
    public class ManageDepartmentsController : Controller
    {


        // GET: ManageDepartments

        MyRepository _connection = new MyRepository();
        public ActionResult Index()
        {
            var list = _connection.GetDepartmentsList().ToList();
            return View(list);
        }

        public ActionResult Create(int id = 0)
        {

            if (id > 0)
            {
                var obj = _connection.GetDepartmentsList().Where(a => a.Department_ID == id).FirstOrDefault();

                return View(obj);
            }
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(SSS.Repo.Model.DepartmentDTO departments)
        {
            // departments.EntryDate = DateTime.Now;
            //int OrganizationID = 0;
            //int BranchID = 0;
            //int LoginUserID = 0;

            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    OrganizationID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    BranchID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}
            //if (Session[SessionKeyItems.LoginUserID] != null)
            //{
            //    LoginUserID = Convert.ToInt32(Session[SessionKeyItems.LoginUserID]);
            //}
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            departments.OrganizationID = OrganizationID;
            departments.BranchID = BranchID;
            //  departments.EntryUserID = LoginUserID;
            departments.PolicyID = 0;
            
            if (departments.Department_ID > 0)
            {
                _connection.UpdateDepartments(departments);
            }
            else
            {
                _connection.InsertDepartments(departments);
            }

            return RedirectToAction("Index");

           
           
        }
    }
}