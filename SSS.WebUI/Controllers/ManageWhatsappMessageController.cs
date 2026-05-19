
using SSS.Common;
using SSS.Repo;
using SSS.Repo.Model;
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
    public class ManageWhatsAppMessagesController : Controller
    {


        // GET: ManageWhatsAppMessages

        MyRepository _connection = new MyRepository();
        public ActionResult Index()
        {
            var list = _connection.GetWhatsAppMessagesList().ToList();
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"];
            }
            else
            {
                ViewBag.FailureMessage = TempData["FailureMessage"];
            }
            return View(list);
        }

        public ActionResult Create(int WhatsAppMessagesId = 0)
        {
            BindDropdown();
            if (WhatsAppMessagesId > 0)
            {
                var obj = _connection.GetWhatsAppMessagesList().Where(a => a.WhatsAppMessagesId == WhatsAppMessagesId).FirstOrDefault();

                return View(obj);
            }
            
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(WhatsAppMessages whatsAppMessages, string sendToAll)
        {
            //int organizationId = 0;
            //int branchId = 0;
            //int loginUserId = 0;
            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    organizationId = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    branchId = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}
            //if (Session[SessionKeyItems.LoginUserID] != null)
            //{
            //    loginUserId = Convert.ToInt32(Session[SessionKeyItems.LoginUserID]);
            //}
            int organizationId = CookieHandler.OrganizationId;
            int branchId = CookieHandler.BranchId;
            int loginUserId = Convert.ToInt32(CookieHandler.LoginUserId);
            whatsAppMessages.OrganizationId = organizationId;
            whatsAppMessages.BranchId = branchId;
            whatsAppMessages.SentByUserId = loginUserId;
            whatsAppMessages.SentDateTime = DateTime.Now;
            var guardIdInt = Convert.ToInt32(whatsAppMessages.GuardId);
            var guardDetails = _connection.GetGuardDetailbyIds(guardIdInt);
            string PhoneNo = guardDetails.Phone;
            if (sendToAll == "on")
            {
                var allRecipients = _connection.sp_getSupervisorsByOrgandBranch(organizationId, branchId, whatsAppMessages.guardTypeId);
                foreach (var recipient in allRecipients)
                {
                    var guardId = "";
                    if (recipient.GuradName != null)
                    {
                        var gdName = recipient.GuradName.Split('-');

                        guardId = Convert.ToInt32(gdName[0]).ToString();
                        var guardName = gdName[1].ToString();
                    }
                    var gDetail = _connection.GetGuardDetailbyIds(Convert.ToInt32(guardId));
                    var message = new WhatsAppMessages
                    {
                        OrganizationId = organizationId,
                        BranchId = branchId,
                        SentByUserId = loginUserId,
                        SentDateTime = DateTime.Now,
                        //Name = whatsAppMessages.Name,
                        Phone = gDetail.Phone,
                        Message = whatsAppMessages.Message
                    };
                    string msg =  whatsAppMessages.Message;
                    var sendMessageonWhatsapp = BusinessManager.SendWhatsAppMassage(gDetail.Phone , msg);
                    if (sendMessageonWhatsapp.Contains("1"))
                    {
                        TempData["SuccessMessage"] = "Message Send Successfully";
                    }
                    else
                    {
                        TempData["FailureMessage"] = "Something Went Wrong";
                    }
                    _connection.InsertWhatsAppMessages(message);
                }
            }
            else
            {
                if (whatsAppMessages.WhatsAppMessagesId > 0)
                {
                    _connection.UpdateWhatsAppMessages(whatsAppMessages);
                }
                else
                {
                    whatsAppMessages.Phone = PhoneNo;
                    _connection.InsertWhatsAppMessages(whatsAppMessages);
                }

            }

            return RedirectToAction("Index");

           

        }
        [HttpPost]
        public JsonResult GetSpecificRoles(int roleTypeId)
        {
            //int branchId = 0;
            //int OrgId = 0;
            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    OrgId = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    branchId = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}
            int OrgId = CookieHandler.OrganizationId;
            int branchId = CookieHandler.BranchId;
            var specificRoles = _connection.sp_getSupervisorsByOrgandBranch(OrgId,branchId,roleTypeId); // Replace with your actual data fetching logic

            var specificRoleSelectList = specificRoles.Select(sr =>
            {
                var parts = sr.GuradName.Split('-');
               
                var guardId = Convert.ToInt32(parts[0]).ToString(); 
                var guardName = parts[1].ToString(); 

                return new
                {
                    value = guardId, 
                    text = guardName 
                };
            }).ToList();

            return Json(specificRoleSelectList);
        }

        public void BindDropdown()
        {
            var serCat = _connection.GetAllGuardsType().ToList();
            ViewBag.GuardTypes = new SelectList(serCat, "GuardsType_ID", "TypeTitle");
        }
    }
}