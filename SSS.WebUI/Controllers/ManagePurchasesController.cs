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
    public class ManagePurchasesController : Controller
    {
        private readonly UnitOfWork _uow = new UnitOfWork();
        private readonly SSS_DBEntities storeDB = new SSS_DBEntities();
        // GET: ManagePurchases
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
            var stock = _uow.StockListRepository.GetFromProc("StockList " + OrganizationID + "," + BranchID);
            return View(stock);
        }
        public ActionResult Crud(int id = 0)
        {
            StockDTO dto = new StockDTO();
            dto.RemainingBalance = 0;
            dto.StockDate = BusinessManager.DateTimeNow().ToString(BusinessManager.GenralDateForamt());
            if (id > 0)
            {
                var model = _uow.StockRepository.GetByID(id);
                dto.ActualQuantity = model.ActualQuantity;
                dto.Branch_ID = model.Branch_ID;
                dto.CreatedBy = model.CreatedBy;
                dto.CreatedDate = model.CreatedDate;
                dto.Item_ID = model.Item_ID;
                dto.Organization_ID = model.Organization_ID;
                dto.RemainingBalance = model.RemainingBalance;
                dto.Remarks = model.Remarks;
                dto.StockDate = model.StockDate.ToString(BusinessManager.GenralDateForamt());
                dto.StockType_ID = model.StockType_ID;
                dto.Stock_ID = model.Stock_ID;
                dto.Vendor_ID = model.Vendor_ID;
                dto.Unit = model.Unit;
                dto.TotalPrice = model.TotalPrice;
                dto.BillCopy = model.BillCopy;
                TempData["imageTemp"] = model.BillCopy;
            }
            BindDropDown();
            return View(dto);
        }
        [HttpPost]
        public string Crud(StockDTO dto)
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
            Stock model = new Stock();
            string result = string.Empty;
            model.ActualQuantity = dto.ActualQuantity;
            model.Branch_ID = dto.Branch_ID;
            model.CreatedBy = dto.CreatedBy;
            model.CreatedDate = dto.CreatedDate;
            model.Item_ID = dto.Item_ID;
            model.Organization_ID = dto.Organization_ID;
            model.RemainingBalance = dto.RemainingBalance;
            model.Remarks = dto.Remarks;
            model.StockDate =Convert.ToDateTime(dto.StockDate);
            model.StockType_ID = dto.StockType_ID;
            model.Stock_ID = dto.Stock_ID;
            model.Vendor_ID = dto.Vendor_ID;
            model.Unit = dto.Unit;
            model.TotalPrice = dto.TotalPrice;
            var bal = _uow.StockBalanceRepository.GetFromProc("StockBalance " + OrganizationID + "," + BranchID+","+dto.Item_ID).FirstOrDefault();
            if (model.ActualQuantity > 0 & model.Unit>0)
            {
                model.TotalPrice = model.Unit * model.ActualQuantity;
            }
            if (bal==null)
            {
                model.RemainingBalance = model.ActualQuantity;
            }
            try
            {
                if (dto.Stock_ID > 0)
                {
                    if (dto.BillCopyPosted != null)
                    {
                        model.BillCopy = UploadImage(AppConstants.StockPurchase, dto.BillCopyPosted);
                    }
                    else
                    {
                        model.BillCopy = Convert.ToString(TempData["imageTemp"]);
                    }
                    if (bal != null)
                    {
                        if (model.StockType_ID == Convert.ToByte(EnumStockTypes.In))
                        {
                            model.RemainingBalance = model.ActualQuantity + (bal.Balance - bal.ActualQuantity);
                        }
                        else
                        {
                            model.RemainingBalance = model.ActualQuantity - (bal.Balance + bal.ActualQuantity);
                        }
                    }
                   

                    _uow.StockRepository.Update(model);
                }
                else
                {
                    if (dto.BillCopyPosted != null)
                    {
                        model.BillCopy = UploadImage(AppConstants.StockPurchase, dto.BillCopyPosted);
                    }
                    else
                    {
                        model.BillCopy = AppConstants.DefaultImage;
                    }
                    if (bal != null)
                    {
                        if (model.StockType_ID == Convert.ToByte(EnumStockTypes.In))
                        {
                            model.RemainingBalance = bal.Balance + model.ActualQuantity;
                        }
                        else
                        {
                            model.RemainingBalance = bal.Balance - model.ActualQuantity;
                        }
                    }
                    model.Branch_ID = BranchID;
                    model.Organization_ID = OrganizationID;
                    model.CreatedBy = LoginUserID;
                    model.CreatedDate = BusinessManager.DateTimeNow();
                    _uow.StockRepository.Insert(model);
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
                _uow.StockRepository.Delete(id);
                _uow.Save();
            }
            return string.Empty;
        }
        public ActionResult GetBalance(int id)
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
            int UsersProfileID = Convert.ToInt32(CookieHandler.LoginUserId);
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
            var vendor = _uow.VendorDropDownRepository.GetFromProc("VendorDropDown " + OrganizationID + "," + BranchID).ToList();
            List<SelectListItem> vendorList = new SelectList(vendor, "Vendor_ID", "VendorName").ToList();
            ViewBag.Vendors = vendorList;
            var type = _uow.StockTypeRepository.Get();
            List<SelectListItem> typeList = new SelectList(type, "StockType_ID", "StockTypeTitle").ToList();
            ViewBag.StockTypes = typeList;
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