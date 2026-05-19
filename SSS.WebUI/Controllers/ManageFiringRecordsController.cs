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
    public class ManageFiringRecordsController : Controller
    {
        private readonly UnitOfWork _uow = new UnitOfWork();
        // GET: ManageFiringRecords
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Bind()
        {
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            var firing = _uow.FiringRecordListRepository.GetFromProc("FiringRecordList " + OrganizationID + "," + BranchID);
            return View(firing);
        }
        public ActionResult Crud(int id = 0)
        {
            FiringRecordDTO dto = new FiringRecordDTO();
            dto.FiringDate = BusinessManager.DateTimeNow().ToString(BusinessManager.GenralDateForamt());
            if (id > 0)
            {
                var model = _uow.FiringRecordRepository.GetByID(id);
                dto.Branch_ID = model.Branch_ID;
                dto.CreatedDate = model.CreatedDate;
                dto.FiringDate = model.FiringDate.ToString(BusinessManager.GenralDateForamt());
                dto.ItemNumber = model.ItemNumber;
                dto.Item_ID = model.Item_ID;
                dto.FiringRecord_ID = model.FiringRecord_ID;
                dto.Guards_ID = model.Guards_ID;
                dto.Organization_ID = model.Organization_ID;
                dto.Remarks = model.Remarks;
                dto.UsersProfile_ID = model.UsersProfile_ID;
                dto.ShotsFired = model.ShotsFired;
                dto.SupervisorName = model.SupervisorName;
            }
            BindDropDown();
            return View(dto);
        }
        [HttpPost]
        public string Crud(FiringRecordDTO dto)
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
            FiringRecord model = new FiringRecord();
            string result = string.Empty;
            model.Branch_ID = dto.Branch_ID;
            model.CreatedDate = dto.CreatedDate;
            model.FiringDate = Convert.ToDateTime(dto.FiringDate);
            model.ItemNumber = dto.ItemNumber;
            model.Item_ID = dto.Item_ID;
            model.FiringRecord_ID = dto.FiringRecord_ID;
            model.Guards_ID = dto.Guards_ID;
            model.Organization_ID = dto.Organization_ID;
            model.Remarks = dto.Remarks;
            model.UsersProfile_ID = dto.UsersProfile_ID;
            model.ShotsFired = dto.ShotsFired;
            model.SupervisorName = dto.SupervisorName;
            try
            {
                if (dto.FiringRecord_ID > 0)
                {
                    _uow.FiringRecordRepository.Update(model);
                }
                else
                {
                    model.UsersProfile_ID = LoginUserID;
                    model.Organization_ID = OrganizationID;
                    model.Branch_ID = BranchID;
                    model.CreatedDate = BusinessManager.DateTimeNow();
                    _uow.FiringRecordRepository.Insert(model);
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
                _uow.FiringRecordRepository.Delete(id);
                _uow.Save();
            }
            return string.Empty;
        }
        private void BindDropDown()
        {
            var item = _uow.ItemRepository.Get();
            List<SelectListItem> itemList = new SelectList(item, "Item_ID", "ItemName").ToList();
            ViewBag.Items = itemList;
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
            var guard = _uow.GuardDropDownRepository.GetFromProc("GuardDropDown " + OrganizationID + "," + BranchID);
            List<SelectListItem> guardList = new SelectList(guard, "Guards_ID", "GuardName").ToList();
            ViewBag.Guards = guardList;
        }
    }
}