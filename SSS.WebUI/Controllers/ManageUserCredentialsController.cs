using Newtonsoft.Json;
using SSS.Common;
using SSS.Repo;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SSS.WebUI.Security;
namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageUserCredentialsController : Controller
    {
        // GET: ManageUserCredentials
        MyRepository _connection = new MyRepository();
        public ActionResult Index()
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
            if (TempData["Massage"] !=null)
            {
                ViewBag.MAssage= TempData["Massage"] ;  
            }



            var list = _connection.GetUserCredentialList(OrganizationID,BranchID).Where(a => a.UsersProfileType_ID != (int)SSS.Common.EnumUserTypes.SuperAdmin).ToList();
            return View(list);
        }

        public ActionResult SendMassage(string phone = "", string Email="", String Password="" , string UserName="")
        {

            string msge = "Dear " + UserName + " Login URL:  " +  @ConfigurationManager.AppSettings["DomainURL"] + "/login" + "  Your Login Email: " + Email + " Your Password: " + Password +  " Thanks "   + @ConfigurationManager.AppSettings["CompnayName"];

            var msg = BusinessManager.SendWhatsAppMassage(phone, msge);
            if (msg.Contains("1"))
            {
                TempData["Massage"] = "Credential Send Succcessfully";
               
            }
            else
            {
                TempData["Massage"] = "Oops ! Some thing went wrong";
                
            }
            return RedirectToAction("Index");


        }
    }
}