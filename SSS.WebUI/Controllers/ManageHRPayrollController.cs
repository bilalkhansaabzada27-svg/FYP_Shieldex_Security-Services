using SSS.Common;
using SSS.Repo;
using System.Web;
using System.Web.Mvc;
using SSS.WebUI.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using SSS.Repo.AdminDTO;

namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageHRPayrollController : Controller
    {
        // GET: ManageHRPayroll
        private HRPayrollRepository _HRPayrollRepo = new HRPayrollRepository();
        private AttendanceMasterDetailRepository _GuardsRepo = new AttendanceMasterDetailRepository();
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult BindDocuments()
        {
            long Guards_ID = CookieHandler.Guards_ID;
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            int UserTypeId = CookieHandler.LoginUserTypeID;

            //if (Session[SessionKeyItems.LoginUserID] != null)
            //{
            //    Guards_ID = Convert.ToInt32(Session[SessionKeyItems.Guards_ID]);
            //}
            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    OrganizationID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    BranchID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}
            //if (Session[SessionKeyItems.GuardsTypeID] != null)
            //{
            //    UserTypeId = Convert.ToInt32(Session[SessionKeyItems.GuardsTypeID]);
            //}
            var guardShifts = _HRPayrollRepo.GetGuardsDocuments(OrganizationID, BranchID, Guards_ID, UserTypeId);
            return View(guardShifts);
        }

        public void BindDropDown()
        {
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    OrganizationID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    BranchID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}

            var guard = _GuardsRepo.GetGuardDropList(OrganizationID, BranchID);
            List<SelectListItem> guardList = new SelectList(guard, "Guards_ID", "GuardName").ToList();
            ViewBag.Guards = guardList;

            var documentType = _HRPayrollRepo.GetGuardDocumentTypeDropList();
            List<SelectListItem> docTypeList = new SelectList(documentType, "DocTypeID", "TypeTitle").ToList();
            ViewBag.DocumentTypes = docTypeList;
        }

        public ActionResult CrudDocuments(int id = 0)
        {
            GuardDocumentsDTO dto = new GuardDocumentsDTO();
            BindDropDown();
            if (id > 0)
            {
                var model = _HRPayrollRepo.GetDocumentById(id);
                dto.DocumentID = model.DocumentID;
                dto.Organization_ID = model.Organization_ID;
                dto.Branch_ID = model.Branch_ID;
                dto.DocTypeID = model.DocTypeID;
                dto.Guards_ID = model.Guards_ID;
                dto.DocumentUrl = model.DocumentUrl;
                TempData["imageTemp"] = model.DocumentUrl;
                dto.DocumentName = model.DocumentName;
                dto.IssueDate = model.IssueDate;
                dto.ExpiryDate = model.ExpiryDate;
                dto.CreateDateTime = model.CreateDateTime;
            }
            return View(dto);
        }

        [HttpPost]
        public string CrudDocuments(GuardDocumentsDTO dto)
        {
            string result = string.Empty;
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
            try
            {
                if (dto.DocumentID > 0)
                {
                    if (dto.DocumentPosted != null)
                    {
                        dto.DocumentUrl = UploadImage(AppConstants.GuardDocuments, dto.DocumentPosted);
                    }
                    else
                    {
                        dto.DocumentUrl = Convert.ToString(TempData["imageTemp"]);
                    }
                    dto.CreateDateTime = DateTime.Now;
                    _HRPayrollRepo.UpdateDocument(dto);
                }
                else
                {
                    dto.Organization_ID = OrganizationID;
                    dto.Branch_ID = BranchID;
                    if (dto.DocumentPosted != null)
                    {
                        dto.DocumentUrl = UploadImage(AppConstants.GuardDocuments, dto.DocumentPosted);
                    }
                    else
                    {
                        dto.DocumentUrl = AppConstants.DefaultImage;
                    }
                    dto.CreateDateTime = DateTime.Now;
                    _HRPayrollRepo.CreateGuardDocument(dto);
                }
            }
            catch (Exception ex)
            {
                result = ex.ToString();
            }
            return string.Empty;
        }

        public string UploadImage(string path, System.Web.HttpPostedFileBase image)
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