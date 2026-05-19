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
    public class ManageVouchersController : Controller
    {
        private readonly UnitOfWork _uow = new UnitOfWork();
        private readonly SSS_DBEntities storeDb = new SSS_DBEntities();
        // GET: ManageVouchers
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
            var voucher = _uow.VoucherHeadListRepository.GetFromProc("VoucherHeadList " + OrganizationID + "," + BranchID);
            Session.Remove(SessionKeyItems.GeneralEntry);
            return View(voucher);
        }
        public ActionResult Crud(int id = 0)
        {
            VouchersDTO dto = new VouchersDTO();
            dto.Voucher_Date = BusinessManager.DateTimeNow().ToString(BusinessManager.GenralDateForamt());
            dto.Amount = 0;
            if (id > 0)
            {
                var head = _uow.VoucherHeadRepository.GetByID(id);
                var entry = _uow.VoucherDetailRepository.Get().Where(a => a.VoucherID == id);
                dto.BranchID = head.BranchID;
                dto.EntryDate = head.EntryDate;
                dto.EntryUserID = head.EntryUserID;
                dto.ModifyDate = head.ModifyDate;
                dto.OrganizationID = head.OrganizationID;
                dto.Reference = head.Reference;
                dto.VoucherID = head.VoucherID;
                dto.Voucher_Date = head.Voucher_Date.ToString(BusinessManager.GenralDateForamt()); ;
                dto.Voucher_No = head.Voucher_No;
                dto.Voucher_Type_ID = head.Voucher_Type_ID;
                List<VoucherEntryDTO> docList = new List<VoucherEntryDTO>();
                foreach (var item in entry)
                {
                    VoucherEntryDTO ent = new VoucherEntryDTO();
                    var account = _uow.ChartofAccountRepository.GetByID(item.AccountID);
                    ent.AccountID = item.AccountID;
                    ent.AccountName = account.Account_Name;
                    if (item.Credit_Amount>0)
                    {
                        ent.Amount = item.Credit_Amount.Value;
                        ent.TransType = "Cr";
                    }
                    else if (item.Debit_Amount>0)
                    {
                        ent.Amount = item.Debit_Amount.Value;
                        ent.TransType = "Dr";
                    }
                    ent.Remarks = item.Remarks;
                    ent.ID = item.VoucherDetailID;
                    docList.Add(ent);
                }
                Session[SessionKeyItems.GeneralEntry] = docList;


            }
            BindDropDown();
            return View(dto);
        }
        [HttpPost]
        public string Crud(VouchersDTO dto)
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
                head.BranchID = dto.BranchID;
                head.EntryDate = dto.EntryDate;
                head.EntryUserID = dto.EntryUserID;
                head.ModifyDate = dto.ModifyDate;
                head.OrganizationID = dto.OrganizationID;
                head.Reference = dto.Reference;
                head.VoucherID = dto.VoucherID;
                head.Voucher_Date =Convert.ToDateTime(dto.Voucher_Date);
                head.Voucher_No = dto.Voucher_No;
                head.Voucher_Type_ID = dto.Voucher_Type_ID;

                if(dto.VoucherID > 0)
                {
                    head.ModifyDate = BusinessManager.DateTimeNow();
                    head.ModifyUserID = LoginUserID;
                    _uow.VoucherHeadRepository.Update(head);
                    _uow.Save();
                    storeDb.DeleteVouchers(head.VoucherID);
                    Crud_Entry(head.VoucherID);
                }
                else
                {
                    var voucherType = _uow.VoucherTypeRepository.GetByID(dto.Voucher_Type_ID);
                    var code = storeDb.VoucherHeadGenerateCode(voucherType.Voucher_Type_Code + "-" +Convert.ToDateTime(dto.Voucher_Date).ToString("yyMM")).FirstOrDefault();
                    head.Voucher_No = code;
                    head.BranchID = BranchID;
                    head.OrganizationID = OrganizationID;
                    head.ModifyDate = BusinessManager.DateTimeNow();
                    head.ModifyUserID = LoginUserID;
                    head.EntryUserID = LoginUserID;
                    head.EntryDate = BusinessManager.DateTimeNow();
                    _uow.VoucherHeadRepository.Insert(head);
                    _uow.Save();
                    Crud_Entry(head.VoucherID);
                }
            }
            catch (Exception ex)
            {
                result = ex.ToString();
            }
            return result;
        }
        public void Crud_Entry(int headId)
        {
            List<VoucherEntryDTO> docList = new List<VoucherEntryDTO>();
            if (Session[SessionKeyItems.GeneralEntry] != null)
            {
                docList = Session[SessionKeyItems.GeneralEntry] as List<VoucherEntryDTO>;
            }

            foreach (var item in docList)
            {
                VoucherDetail entry = new VoucherDetail();
                entry.AccountID = item.AccountID;
                entry.Remarks = item.Remarks;
                entry.VoucherID = headId;
                if (item.TransType == "Dr")
                {
                    entry.Debit_Amount = item.Amount;
                    entry.Credit_Amount = 0;
                }
                else if(item.TransType == "Cr")
                {
                    entry.Credit_Amount = item.Amount;
                    entry.Debit_Amount = 0;
                }
                _uow.VoucherDetailRepository.Insert(entry);
                _uow.Save();
            }

        }
        public ActionResult GeneralEntryBind(VouchersDTO dto)
        {
            List<VoucherEntryDTO> docList = new List<VoucherEntryDTO>();

            if (Session[SessionKeyItems.GeneralEntry] != null)
            {
                docList = Session[SessionKeyItems.GeneralEntry] as List<VoucherEntryDTO>;
            }
            return View(docList);
        }
        public void AddEntry(VouchersDTO dto)
        {
            List<VoucherEntryDTO> docList = new List<VoucherEntryDTO>();

            if (Session[SessionKeyItems.GeneralEntry] != null)
            {
                docList = Session[SessionKeyItems.GeneralEntry] as List<VoucherEntryDTO>;
            }
            VoucherEntryDTO doc = new VoucherEntryDTO();
            var account = _uow.ChartofAccountRepository.GetByID(dto.AccountID);
            doc.AccountName = account.Account_Name;
                doc.ID = docList.Count()+1;
            doc.AccountID = dto.AccountID;
            doc.Amount = dto.Amount;
            doc.Remarks = dto.Remarks;
            doc.TransType = dto.TransType;
                docList.Add(doc);
                Session[SessionKeyItems.GeneralEntry] = docList;
        }
        public void RemoveEntry(long id)
        {
            List<VoucherEntryDTO> docList = new List<VoucherEntryDTO>();

            if (Session[SessionKeyItems.GeneralEntry] != null)
            {
                docList = Session[SessionKeyItems.GeneralEntry] as List<VoucherEntryDTO>;
            }
            if (id > 0)
            {
                docList.Remove(docList.Single(a => a.ID == id));
                Session[SessionKeyItems.GeneralEntry] = docList;
            }
        }
        public string Delete(int id)
        {
            if (id > 0)
            {
                storeDb.DeleteVouchers(id);
                _uow.VoucherHeadRepository.Delete(id);
                _uow.Save();
            }
            return string.Empty;
        }
        public ActionResult VoucherDetail(int id)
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
            var detail = _uow.GeneralEntryDetailRepository.GetFromProc("GeneralEntryDetail " + OrganizationID + "," + BranchID+","+id);
            return View(detail);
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
            SystemLookUpRepository _lookUpRepository = new SystemLookUpRepository();
            var trans = new SelectList(_lookUpRepository.TransType(), "Title", "Title").ToList();
            ViewBag.Transactions = trans;
        }
    }
}