using SSS.Common;
using SSS.Common.DTO;
using SSS.EF;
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
    public class ManageMaintenanceRecordController : Controller
    {
        private readonly UnitOfWork _uow = new UnitOfWork();
        // GET: ManageMaintenanceRecord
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
            var items = _uow.MaintenanceRecordListRepository.GetFromProc("MaintenanceRecordList " + OrganizationID + "," + BranchID);
            return View(items);
        }
        public ActionResult Crud(int id = 0)
        {
            MaintenanceRecordDTO dto = new MaintenanceRecordDTO();
            dto.ServiceDate = BusinessManager.DateTimeNow().ToString(BusinessManager.GenralDateForamt());
            dto.NextDueDate = BusinessManager.DateTimeNow().ToString(BusinessManager.GenralDateForamt());
            if (id > 0)
            {
                var model = _uow.MaintenanceRecordRepository.GetByID(id);
                dto.Branch_ID = model.Branch_ID;
                dto.CreatedDate = model.CreatedDate;
                dto.Description = model.Description;
                dto.ItemNumber = model.ItemNumber;
                dto.Item_ID = model.Item_ID;
                dto.MaintenanceRecord_ID = model.MaintenanceRecord_ID;
                dto.NextDueDate = model.NextDueDate.Value.ToString(BusinessManager.GenralDateForamt());
                dto.Organization_ID = model.Organization_ID;
                dto.ServiceDate = model.ServiceDate.Value.ToString(BusinessManager.GenralDateForamt());
                dto.UsersProfile_ID = model.UsersProfile_ID;
                dto.RepairedBy = model.RepairedBy;
                dto.SupervisorName = model.SupervisorName;
                dto.BillCopy = model.BillCopy;
                TempData["imageTemp"] = model.BillCopy;

            }
            BindDropDown();
            return View(dto);
        }
        [HttpPost]
        public string Crud(MaintenanceRecordDTO dto)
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
            MaintenanceRecord model = new MaintenanceRecord();
            string result = string.Empty;
            model.Branch_ID = dto.Branch_ID;
            model.CreatedDate = dto.CreatedDate;
            model.Description = dto.Description;
            model.ItemNumber = dto.ItemNumber;
            model.Item_ID = dto.Item_ID;
            model.MaintenanceRecord_ID = dto.MaintenanceRecord_ID;
            model.NextDueDate =Convert.ToDateTime(dto.NextDueDate);
            model.Organization_ID = dto.Organization_ID;
            model.ServiceDate =Convert.ToDateTime(dto.ServiceDate);
            model.UsersProfile_ID = dto.UsersProfile_ID;
            model.RepairedBy = dto.RepairedBy;
            model.SupervisorName = dto.SupervisorName;
            model.BillCopy = dto.BillCopy;
            try
            {
                if (dto.MaintenanceRecord_ID > 0)
                {
                    if (dto.BillCopyPosted != null)
                    {
                        model.BillCopy = UploadImage(AppConstants.MaintenanceRecord, dto.BillCopyPosted);
                    }
                    else
                    {
                        model.BillCopy = Convert.ToString(TempData["imageTemp"]);
                    }
                    _uow.MaintenanceRecordRepository.Update(model);
                }
                else
                {
                    if (dto.BillCopyPosted != null)
                    {
                        model.BillCopy = UploadImage(AppConstants.MaintenanceRecord, dto.BillCopyPosted);
                    }
                    else
                    {
                        model.BillCopy = AppConstants.DefaultImage;
                    }
                    model.UsersProfile_ID = LoginUserID;
                    model.Organization_ID = OrganizationID;
                    model.Branch_ID = BranchID;
                    model.CreatedDate = BusinessManager.DateTimeNow();
                    _uow.MaintenanceRecordRepository.Insert(model);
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
                _uow.MaintenanceRecordRepository.Delete(id);
                _uow.Save();
            }
            return string.Empty;
        }
        private void BindDropDown()
        {
            var item = _uow.ItemRepository.Get();
            List<SelectListItem> itemList = new SelectList(item, "Item_ID", "ItemName").ToList();
            ViewBag.Items = itemList;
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