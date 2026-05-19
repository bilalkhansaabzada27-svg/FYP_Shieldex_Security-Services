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
    public class ManageDepartmentDesignationController : Controller
    {
        // GET: ManageDepartmentDesignation
        MyRepository _connection = new MyRepository();
        public ActionResult Index()
        {
            var list = _connection.GetGetDepartmentDesignation().ToList();
            return View(list);
        }

        public ActionResult Create(int id = 0)
        {
            BindDropdown();

            if (id > 0)
            {
                var obj = _connection.GetDepartmentDesignationlist().Where(a => a.Id == id).FirstOrDefault();

                return View(obj);
            }
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(DepartmentDesignation departmentdesignation)
        {

            BindDropdown();
            //int LoginUserID = 0;
            //if (Session[SessionKeyItems.LoginUserID] != null)
            //{
            //    LoginUserID = Convert.ToInt32(Session[SessionKeyItems.LoginUserID]);
            //}
            int LoginUserID = Convert.ToInt32(CookieHandler.LoginUserId);
            departmentdesignation.CreatedByUserId=LoginUserID;
            departmentdesignation.CreatedDate = DateTime.Now;
            if (departmentdesignation.Id > 0)
            {
                _connection.UpdateDepartmentDesignation(departmentdesignation);
            }
            else
            {
                _connection.InsertDepartmentDesignation(departmentdesignation);
            }

            return RedirectToAction("Index");
        }


        public void BindDropdown()
        {
            var departmentslist = _connection.GetDepartmentsList().ToList();
            ViewBag.departmenttype = new SelectList(departmentslist, "Department_ID", "Name");

           
        }

    }
}