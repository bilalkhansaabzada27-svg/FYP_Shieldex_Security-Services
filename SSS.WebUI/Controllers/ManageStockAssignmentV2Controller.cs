using SSS.Common;
using SSS.Common.DTO;
using SSS.WebUI.Security;
using SSS.EF;
using SSS.Repository.Implementation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SSS.Repo;

namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageStockAssignmentV2Controller : Controller
    {
        private readonly UnitOfWork _uow = new UnitOfWork();
        private readonly SSS_DBEntities storeDB = new SSS_DBEntities();
        MyRepository _connection = new MyRepository();
        // GET: ManageStockAssignmentV2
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
            var stockAssign = _uow.StockAssignmentListRepository.GetFromProc("StockAssignmentList " + OrganizationID + "," + BranchID);
            return View(stockAssign);
        }
        public ActionResult Crud(int id = 0)
        {
            //   StockAssignmentDTO dto = new StockAssignmentDTO();
            Repo.AdminDTO.StockAssignmentDTO dto = new Repo.AdminDTO.StockAssignmentDTO();
            dto.AssignDate = BusinessManager.DateTimeNow().ToString(BusinessManager.GenralDateForamt());
            //dto.FromTime = DateTime.Now;
            //dto.ToTime = DateTime.Now.AddHours(1);
            if (id > 0)
            {
                // var model = _uow.StockAssignmentRepository.GetByID(id);
                var model = _connection.GetStockAssignmentByID(id);
                //  dto.AssignDate = model.AssignDate.ToString(BusinessManager.GenralDateForamt());
                dto.AssignDate = model.AssignDate.ToString(BusinessManager.GenralDateForamt());
                dto.AssignTo_ID = model.AssignTo_ID;
                dto.Branch_ID = model.Branch_ID;
                dto.CreatedBy = model.CreatedBy;
                dto.CreatedDate = model.CreatedDate;
                dto.ItemNo = model.ItemNo;
                dto.Item_ID = model.Item_ID;
                dto.Organization_ID = model.Organization_ID;
                dto.Quantity = model.Quantity;
                dto.Remarks = model.Remarks;
                dto.StockAssign_ID = model.StockAssign_ID;
                dto.StockType_ID = model.StockType_ID;
                dto.RemainingBalance = model.RemainingBalance;
                dto.AssignToDate = model.AssignToDate;
                dto.FromTime = model.FromTime;
                dto.ToTime = model.ToTime;

            }
            BindDropDown();
            return View(dto);
        }
        [HttpPost]
        public string Crud(Repo.AdminDTO.StockAssignmentDTO dto)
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
            //  StockAssignment model = new StockAssignment();
            Repo.Model.StockAssignment model = new Repo.Model.StockAssignment();
            string result = string.Empty;
            model.AssignDate = Convert.ToDateTime(dto.AssignDate);
            model.AssignTo_ID = dto.AssignTo_ID;
            model.Branch_ID = dto.Branch_ID;
            model.CreatedBy = dto.CreatedBy;
            model.CreatedDate = dto.CreatedDate;
            model.ItemNo = dto.ItemNo;
            model.Item_ID = dto.Item_ID;
            model.Organization_ID = dto.Organization_ID;
            model.Quantity = dto.Quantity;
            model.Remarks = dto.Remarks;
            model.StockAssign_ID = dto.StockAssign_ID;
            model.StockType_ID = dto.StockType_ID;
            model.AssignToDate = dto.AssignToDate;
            model.FromTime = dto.FromTime;
            model.ToTime = dto.ToTime;
            if (dto.StockType_ID == (int)EnumStockTypes.In)
            {
                model.RemainingBalance = dto.RemainingBalance + dto.Quantity;
            }
            else
            {
                model.RemainingBalance = dto.RemainingBalance - dto.Quantity;
            }
            try
            {
                if (dto.StockAssign_ID > 0)
                {
                    // delete existing stock
                    // _uow.StockAssignmentRepository.Update(model);
                    model.CreatedDate = BusinessManager.DateTimeNow();
                    _connection.UpdateStockAssignment(model);
                }
                else
                {
                    model.CreatedBy = LoginUserID;
                    model.Branch_ID = BranchID;
                    model.Organization_ID = OrganizationID;
                    model.CreatedDate = BusinessManager.DateTimeNow();
                    //  _uow.StockAssignmentRepository.Insert(model);
                    _connection.InsertStockAssignment(model);
                }
                //_uow.Save();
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
                _uow.StockAssignmentRepository.Delete(id);
                _uow.Save();
            }
            return string.Empty;
        }
        public ActionResult GetBalance(int id = 0)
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
            var balance = storeDB.AllStockBalance(OrganizationID, BranchID, id).FirstOrDefault();
            return Json(balance.Value, JsonRequestBehavior.AllowGet);
        }
        private void BindDropDown()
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
            var guard = _uow.GuardDropDownRepository.GetFromProc("GuardDropDown " + OrganizationID + "," + BranchID);
            List<SelectListItem> guardList = new SelectList(guard, "Guards_ID", "GuardName").ToList();
            ViewBag.Guards = guardList;
            var type = _uow.StockTypeRepository.Get();
            List<SelectListItem> typeList = new SelectList(type, "StockType_ID", "StockTypeTitle").ToList();
            ViewBag.StockTypes = typeList;
            var item = _uow.ItemRepository.Get();
            List<SelectListItem> itemList = new SelectList(item, "Item_ID", "ItemName").ToList();
            ViewBag.Items = itemList;
        }
        
    }
}