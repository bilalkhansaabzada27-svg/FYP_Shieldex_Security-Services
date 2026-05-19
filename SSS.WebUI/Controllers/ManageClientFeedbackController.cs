using SSS.Common;
using SSS.Common.DTO;
using SSS.EF;
using SSS.Repo;
using SSS.Repo.Model;
using SSS.Repository.Implementation;
using SSS.WebUI.Security;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageClientFeedbackController : Controller
    {
        private readonly UnitOfWork _uow = new UnitOfWork();
        MyRepository _connection = new MyRepository();
        // GET: ManageClientFeedback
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
            var feedback = _uow.ClientsFeedbackListRepository.GetFromProc("ClientsFeedbackList " + OrganizationID + "," + BranchID);
            return View(feedback);
        }

        public ActionResult Crud(int id = 0)
        {
            ClientFeedbackDTO dto = new ClientFeedbackDTO();
            dto.FeedbackDate = BusinessManager.DateTimeNow().ToString(BusinessManager.GenralDateForamt());

            if (id > 0)
            {
                var model = _uow.ClientsFeedbackRepository.GetByID(id);

                dto.Branch_ID = model.Branch_ID;
                dto.ClientRemarks = model.ClientRemarks;
                dto.ClientsFeedback_ID = model.ClientsFeedback_ID;
                dto.Clients_ID = model.Clients_ID;
                dto.FeedbackDate = model.FeedbackDate.ToString(BusinessManager.GenralDateForamt());
                dto.GuardsPerformance = model.GuardsPerformance;
                dto.GunCondition = model.GunCondition;
                dto.IsDeleted = model.IsDeleted;
                dto.Organization_ID = model.Organization_ID;
                dto.Punctuality = model.Punctuality;
                dto.RemarksbySupervisor = model.RemarksbySupervisor;
                dto.UniformRating = model.UniformRating;
                dto.UsersProfile_ID = model.UsersProfile_ID;
                dto.ScannedForm = model.ScannedForm;                
                TempData["imageTemp"] = model.ScannedForm;
            }

            BindDropDown();
            if (id > 0)
            {
                ViewBag.Guards = new SelectList(_connection.GetGuardsByClient(Convert.ToInt32(dto.Clients_ID)), "Guards_ID", "GuardName");
            }
            return View(dto);
        }
        [HttpPost]
        public string Crud(ClientFeedbackDTO dto)
        {
            //int LoginUserID = 0;
            //if (Session[SessionKeyItems.LoginUserID] != null)
            //{
            //    LoginUserID = Convert.ToInt32(Session[SessionKeyItems.LoginUserID]);
            //}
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
            int LoginUserID = Convert.ToInt32(CookieHandler.LoginUserId);
            ClientsFeedback model = new ClientsFeedback();
            string result = string.Empty;
            model.Branch_ID = dto.Branch_ID;
            model.ClientRemarks = dto.ClientRemarks;
            model.ClientsFeedback_ID = dto.ClientsFeedback_ID;
            model.Clients_ID = dto.Clients_ID;
            model.FeedbackDate = Convert.ToDateTime(dto.FeedbackDate);
            model.GuardsPerformance = dto.GuardsPerformance;
            model.GunCondition = dto.GunCondition;
            model.IsDeleted = dto.IsDeleted;
            model.Organization_ID = dto.Organization_ID;
            model.Punctuality = dto.Punctuality;
            model.RemarksbySupervisor = dto.RemarksbySupervisor;
            model.ScannedForm = dto.ScannedForm;
            model.UniformRating = dto.UniformRating;
            model.UsersProfile_ID = dto.UsersProfile_ID;
            try
            {
                if (dto.ClientsFeedback_ID > 0)
                {
                    if (dto.ScannedFormPosted != null)
                    {
                        model.ScannedForm = UploadImage(AppConstants.ClientFeedback, dto.ScannedFormPosted);
                    }
                    else
                    {
                        model.ScannedForm = Convert.ToString(TempData["imageTemp"]);
                    }
                    _uow.ClientsFeedbackRepository.Update(model);
                }
                else
                {
                    if (dto.ScannedFormPosted != null)
                    {
                        model.ScannedForm = UploadImage(AppConstants.ClientFeedback, dto.ScannedFormPosted);
                    }
                    else
                    {
                        model.ScannedForm = AppConstants.DefaultImage;
                    }
                    model.UsersProfile_ID = LoginUserID;
                    model.Organization_ID = OrganizationID;
                    model.Branch_ID = BranchID;
                    model.IsDeleted = false;
                    model.FeedbackDate = BusinessManager.DateTimeNow();
                    _uow.ClientsFeedbackRepository.Insert(model);
                }
                _uow.Save();
            }
            catch (Exception ex)
            {
                result = ex.ToString();
            }
            return result;
        }
        
        public string Delete(int id)
        {
            if (id > 0)
            {
                _uow.ClientsFeedbackRepository.Delete(id);
                _uow.Save();
            }
            return string.Empty;
        }
        private void BindDropDown()
        {
            //int OrganizationID = 0;
            //int BranchID = 0;
            int clientId = 0;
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
            var clients = _uow.ClientDropDownRepository.GetFromProc("ClientDropDown " + OrganizationID + "," + BranchID).ToList();
            List<SelectListItem> clientsList = new SelectList(clients, "Clients_ID", "Title").ToList();
            ViewBag.Client = clientsList;
            SystemLookUpRepository _lookUpRepository = new SystemLookUpRepository();
            var feedback = new SelectList(_lookUpRepository.GetFeedbackList(), "Title", "Title").ToList();
            ViewBag.FeedbackList = feedback;
            var guards = _connection.GetGuardsByClient(clientId);
            ViewBag.Guards = new SelectList(guards, "Guards_ID", "GuardName");
        }


        [HttpGet]
        public JsonResult GetGuardsByClient(int clientId)
        {
            var guards = _connection.GetGuardsByClient(clientId);
            var guardList = guards.Select(g => new SelectListItem
            {
                Value = g.Guards_ID.ToString(),
                Text = g.GuardName
            }).ToList();
            return Json(guardList, JsonRequestBehavior.AllowGet);
        }

        public string UploadImage(string path, HttpPostedFileBase image)
        {
            string result = string.Empty;
            if (path != string.Empty && image != null)
            {
                var fileName = BusinessManager.GetRandomNumber(10) + image.FileName;
                image.SaveAs(HttpContext.Server.MapPath(path) + fileName);
                result = fileName;
            }
            return result;
        }
        
    }
}