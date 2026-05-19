using SSS.Common;
using SSS.Repo;
using SSS.WebUI.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SSS.WebUI.Controllers
{
    public class UserLoginhistoryController : Controller
    {
        // GET: ~/UserLoginhistory/Index


        // GET: ManageDepartments

        MyRepository _connection = new MyRepository();
        public ActionResult Index()
        {
            // departments.EntryDate = DateTime.Now;
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            int LoginUserID = Convert.ToInt32(CookieHandler.LoginUserId);
            int LogginUserTypeId = CookieHandler.LoginUserTypeID;            
            
            if (LogginUserTypeId == 1)
            {
                var list = _connection.GetAllUserLoggedInLoggs().ToList();

                if (BranchID > 0)
                {
                    list = list.Where(w => w.Branch_ID == BranchID).ToList();
                }
                else if (OrganizationID > 0)
                {
                    list = list.Where(w => w.Organization_ID == OrganizationID).ToList();
                }
                return View(list);
            }
            else if(LogginUserTypeId == 2)
            {
                var list = _connection.GetAllUserLoggedInLoggs().ToList();
                if (OrganizationID > 0)
                {
                    list = list.Where(w => w.Organization_ID == OrganizationID).ToList();
                }
                return View(list);
            }
            else if (LogginUserTypeId == 3)
            {
                var list = _connection.GetAllUserLoggedInLoggs().ToList();
                if (BranchID > 0)
                {
                    list = list.Where(w => w.Branch_ID == BranchID).ToList();
                }
                return View(list);
            }           
            else
            {
                var list = _connection.GetAllUserLoggedInLoggs().ToList();
                list = list.Where(w => w.LogginUserID == LoginUserID).ToList();               
                return View(list);
            }
            //return View(list);
        }
    }
}