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
    public class ManageOpeningBalanceController : Controller
    {
        private readonly UnitOfWork _uow = new UnitOfWork();
        private readonly SSS_DBEntities storeDb = new SSS_DBEntities();
        // GET: ManageOpeningBalance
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
            var openingBalance = _uow.VoucherOpeningBalanceRepository.GetFromProc("VoucherOpeningBalance " + OrganizationID + "," + BranchID);
            return View(openingBalance);
        }
        public ActionResult Crud(int id=0)
        {
            OpeningBalanceDTO dto = new OpeningBalanceDTO();
            dto.Voucher_Date = BusinessManager.DateTimeNow().ToString(BusinessManager.GenralDateForamt());
            dto.Credit_Amount = 0;
            dto.Debit_Amount = 0;
            if (id > 0)
            {
                var head = _uow.VoucherHeadRepository.GetByID(id);
                var detail = _uow.VoucherDetailRepository.Get().Where(a=>a.VoucherID == head.VoucherID).FirstOrDefault();
                dto.VoucherDetailID = detail.VoucherDetailID;
                dto.AccountID = detail.AccountID;
                dto.BranchID = head.BranchID;
                dto.Credit_Amount = detail.Credit_Amount.Value;
                dto.Debit_Amount = detail.Debit_Amount.Value;
                dto.EntryDate = head.EntryDate.Value;
                dto.EntryUserID = head.EntryUserID.Value;
                dto.IsOpening = head.IsOpening.Value;
                dto.ModifyDate = head.ModifyDate.Value;
                dto.ModifyUserID = head.ModifyUserID.Value;
                dto.OrganizationID = head.OrganizationID;
                dto.Remarks = detail.Remarks;
                dto.VoucherID = head.VoucherID;
                dto.Voucher_Date = head.Voucher_Date.ToString(BusinessManager.GenralDateForamt());
                dto.Voucher_No = head.Voucher_No;
                dto.Voucher_Type_ID =head.Voucher_Type_ID;
            }
            BindDropDown();
            return View(dto);
        }
        [HttpPost]
        public string Crud(OpeningBalanceDTO dto)
        {
            string result = string.Empty;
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
            try
            {
                VoucherHead head = new VoucherHead();
                VoucherDetail detail = new VoucherDetail();
                detail.AccountID = dto.AccountID;
                head.BranchID = dto.BranchID;
                detail.Credit_Amount = dto.Credit_Amount;
                detail.Debit_Amount = dto.Debit_Amount;
                head.EntryDate = dto.EntryDate;
                head.EntryUserID = dto.EntryUserID;
                head.IsOpening = dto.IsOpening;
                head.ModifyDate = dto.ModifyDate;
                head.ModifyUserID = dto.ModifyUserID;
                head.OrganizationID = dto.OrganizationID;
                detail.Remarks = dto.Remarks;
                head.VoucherID = dto.VoucherID;
                detail.VoucherID = dto.VoucherID;
                head.Voucher_Date =Convert.ToDateTime(dto.Voucher_Date);
                head.Voucher_No = dto.Voucher_No;
                head.Voucher_Type_ID = dto.Voucher_Type_ID;
                detail.VoucherDetailID = dto.VoucherDetailID;
                if (dto.VoucherID > 0)
                {
                    head.ModifyDate = BusinessManager.DateTimeNow();
                    head.EntryUserID = LoginUserID;
                    _uow.VoucherHeadRepository.Update(head);
                    _uow.VoucherDetailRepository.Update(detail);
                    _uow.Save();
                }
                else
                {
                    var voucherType = _uow.VoucherTypeRepository.GetByID(dto.Voucher_Type_ID);
                    var code = storeDb.VoucherHeadGenerateCode(voucherType.Voucher_Type_Code + "-" + Convert.ToDateTime(dto.Voucher_Date).ToString("yyMM")).FirstOrDefault();
                    head.Voucher_No = code;
                    head.OrganizationID = OrganizationID;
                    head.BranchID = BranchID;
                    head.EntryDate = BusinessManager.DateTimeNow();
                    head.EntryUserID = LoginUserID;
                    head.ModifyDate = BusinessManager.DateTimeNow();
                    head.ModifyUserID = LoginUserID;
                    head.IsOpening = true;
                    _uow.VoucherHeadRepository.Insert(head);
                    _uow.Save();
                    detail.VoucherID = head.VoucherID;
                    _uow.VoucherDetailRepository.Insert(detail);
                    _uow.Save();
                }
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
                var model = _uow.VoucherDetailRepository.Get().Where(a => a.VoucherID == id);
                foreach (var item in model)
                {
                    _uow.VoucherDetailRepository.Delete(item.VoucherDetailID);
                }
                _uow.VoucherHeadRepository.Delete(id);
                _uow.Save();
            }
            return string.Empty;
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
            var voucherType = _uow.VoucherTypeRepository.Get();
            List<SelectListItem> voucherTypeList = new SelectList(voucherType, "Voucher_Type_ID", "Voucher_Type_Name").ToList();
            ViewBag.Vouchers = voucherTypeList;
            var head = _uow.ChartofAccountRepository.Get().Where(a => a.Account_Level == 4
                & a.BranchID == BranchID & a.OrganizationID == OrganizationID).ToList();
            List<SelectListItem> HeadAccountsList = new SelectList(head, "AccountID", "Account_Name").ToList();
            ViewBag.HeadAccounts = HeadAccountsList;
        }
        
    }
}