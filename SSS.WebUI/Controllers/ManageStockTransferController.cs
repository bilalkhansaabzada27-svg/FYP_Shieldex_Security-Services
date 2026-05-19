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

namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageStockTransferController : Controller
    {
        private readonly UnitOfWork _uow = new UnitOfWork();
        private readonly SSS_DBEntities storeDB = new SSS_DBEntities();
        // GET: ManageStock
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
            var stockTransfer = _uow.StockTransferListRepository.GetFromProc("StockTransferList " + OrganizationID + "," + BranchID);
            return View(stockTransfer);
        }
        public ActionResult Crud(int id = 0)
        {
            
            StockTransferDTO dto = new StockTransferDTO();
            dto.TransDate = BusinessManager.DateTimeNow().ToString(BusinessManager.GenralDateForamt());
            if (id > 0)
            {
                var model = _uow.StockTransferRepository.GetByID(id);
                dto.Branch_ID = model.Branch_ID;
                dto.CreatedBy = model.CreatedBy;
                dto.CreatedDate = model.CreatedDate;
                dto.FromLocation = model.FromLocation;
                dto.Item_ID = model.Item_ID;
                dto.Organization_ID = model.Organization_ID;
                dto.Quantity = model.Quantity;
                dto.Remarks = model.Remarks;
                dto.StockTrans_ID = model.StockTrans_ID;
                dto.StockType_ID = model.StockType_ID;
                dto.ToLocation = model.ToLocation;
                dto.TransDate = model.TransDate.ToString(BusinessManager.GenralDateForamt());
                dto.RemainingBalance = model.RemainingBalance;
            }
            BindDropDown();
            return View(dto);
        }
        [HttpPost]
        public string Crud(StockTransferDTO dto)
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
            StockTransfer model = new StockTransfer();
            string result = string.Empty;
            model.Branch_ID = dto.Branch_ID;
            model.CreatedBy = dto.CreatedBy;
            model.CreatedDate = dto.CreatedDate;
            model.FromLocation = dto.FromLocation;
            model.Item_ID = dto.Item_ID;
            model.Organization_ID = dto.Organization_ID;
            model.Quantity = dto.Quantity;
            model.Remarks = dto.Remarks;
            model.StockTrans_ID = dto.StockTrans_ID;
            model.StockType_ID = dto.StockType_ID;
            model.ToLocation = dto.ToLocation;
            model.TransDate =Convert.ToDateTime(dto.TransDate);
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
                if (dto.StockTrans_ID > 0)
                {
                    _uow.StockTransferRepository.Update(model);
                }
                else
                {
                    model.CreatedBy = LoginUserID;
                    model.Organization_ID = OrganizationID;
                    model.Branch_ID = BranchID;
                    model.CreatedDate = BusinessManager.DateTimeNow();
                    _uow.StockTransferRepository.Insert(model);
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
                _uow.StockTransferRepository.Delete(id);
                _uow.Save();
            }
            return string.Empty;
        }
        public ActionResult GetBalance(int id=0)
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
            var balance = storeDB.AllStockBalance(OrganizationID, BranchID,id).FirstOrDefault();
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
            var branche = _uow.UsersProfileBranchesDropDownRepository.GetFromProc("UsersProfileBranchesDropDown " + OrganizationID).ToList();
            List<SelectListItem> branchesList = new SelectList(branche, "UsersProfile_ID", "UserName").ToList();
            ViewBag.Branches = branchesList;
            var type = _uow.StockTypeRepository.Get();
            List<SelectListItem> typeList = new SelectList(type, "StockType_ID", "StockTypeTitle").ToList();
            ViewBag.StockTypes = typeList;
            var item = _uow.ItemRepository.Get();
            List<SelectListItem> itemList = new SelectList(item, "Item_ID", "ItemName").ToList();
            ViewBag.Items = itemList;
        }

        [HttpPost]
        public JsonResult GetToLocations(int selectedLocationId)
        {
            //int OrganizationID = 0;            
            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    OrganizationID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            int OrganizationID = CookieHandler.OrganizationId;            
            var allLocations = _uow.UsersProfileBranchesDropDownRepository.GetFromProc("UsersProfileBranchesDropDown " + OrganizationID).ToList(); 
            
            var filteredLocations = allLocations.Where(l => l.UsersProfile_ID != selectedLocationId).ToList();
            
            var selectListItems = filteredLocations.Select(l => new SelectListItem
            {
                Value = l.UsersProfile_ID.ToString(),
                Text = l.UserName
            });

            return Json(selectListItems);
        }

    }
}