using Microsoft.ApplicationInsights.Web;
using SSS.Common;
using SSS.EF;
using SSS.Repo;
using SSS.Repo.AdminDTO;
using SSS.Repo.Model;
using SSS.Repository.Implementation;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.Entity;
using System.Diagnostics;
using System.IdentityModel.Metadata;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SSS.WebUI.Security;
namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageReceiptsController : Controller
    {
        private readonly UnitOfWork _uow = new UnitOfWork();
        private readonly SSS_DBEntities storeDB = new SSS_DBEntities();
        MyRepository _connection = new MyRepository();
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Bind()
        {

            List<SSS.Repo.Model.Billing.BillingHead> gl = new List<Repo.Model.Billing.BillingHead>();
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
            List<PaymentReceiptDTO> list = new List<PaymentReceiptDTO>();


            list = _connection.GetPaymentReceipt(BranchID);


            return View(list);

            //  var billing = _uow.BillingListRepository.GetFromProc("BillingList " + OrganizationID + "," + BranchID);
            // return View(billing);
        }

        public ActionResult Crud_Receipt(int id = 0)
        {
            ReceiptDTO dto = new ReceiptDTO();


            if (CookieHandler.OrganizationId>0 & CookieHandler.BranchId>0)
            {
                dto.BranchID = CookieHandler.BranchId;
                dto.OrganizationID = CookieHandler.OrganizationId;

            }

            dto.ReceiptDate = BusinessManager.DateTimeNow();


            dto.EntryDate = BusinessManager.DateTimeNow();
            dto.EntryUserID = Convert.ToInt32(CookieHandler.LoginUserId);

            var Prefix = "CRV" + "-" + DateTime.Now.ToString("yyMM");
            dto.FeeReceiptNo = Prefix + Guid.NewGuid();
            BindDropDown();
            return View(dto);
        }
        [HttpPost]
        public string Crud_Receipt(ReceiptDTO dto)
        {
            string result = string.Empty;
            try
            {
                //  Payments Receipt  Configuration By Tahir Hussain
                var head = new VoucherHead();
                int headid = 0;
                head.BranchID = (int)dto.BranchID;
                head.OrganizationID = (int)dto.OrganizationID;
                head.Voucher_Date = dto.ReceiptDate;
                head.Voucher_No = dto.FeeReceiptNo;

                head.Voucher_Type_ID = 2;
                head.Reference = "";
                head.EntryDate = BusinessManager.DateTimeNow();
                head.ModifyDate = dto.ModifyDate;
                head.ProcessID = -1;
                head.EntryUserID = dto.EntryUserID;
                head.IsOpening = false;
                head.Checked = false;
                head.Posted = false;
                head.Discountamount = 0;
                head.ModifyDate = BusinessManager.DateTimeNow();
                head.Voucher_Date = BusinessManager.DateTimeNow();


                _uow.VoucherHeadRepository.Insert(head);
                _uow.Save();
                PaymentReceipt model = new PaymentReceipt();
                model.BranchID = dto.BranchID;
                model.ReceiptNo = dto.FeeReceiptNo;
                model.Cheque_No = "";
                int AccountId = 0;
                int LoginAccountId = 0;
                using (MyRepository mr = new MyRepository())
                {
                    var client = mr.GetClientById((long)dto.ClientId);
                    if (client != null)
                    {
                        AccountId = client.AccountID;
                    }
                    var user = mr.GetUsersProfileById(dto.EntryUserID.Value);
                    if (user != null)
                    {
                        LoginAccountId = (int)user.Account_ID;
                    }
                }

                model.ClientAccountID = AccountId;
                model.ClientID = dto.ClientId;
                model.ReceiptAmount = dto.ReceiptAmount;
              
                model.Cheque_Date = BusinessManager.DateTimeNow();
                model.Refrence = "";
                model.Discountamount = 0;
                model.EntryDate = dto.EntryDate;
                model.ModifyDate = BusinessManager.DateTimeNow();
                model.OrganizationID = dto.OrganizationID;
                model.ParialFeeVoucherID = head.VoucherID;
                model.Remarks = dto.Remarks;
                model.VoucherID = head.VoucherID;
                model.VucherOfPrevious = BusinessManager.DateTimeNow();
                model.ReceiptDate = BusinessManager.DateTimeNow();
                model.TransactionType = "Cash";
                model.EntryUserID= dto.EntryUserID;
             
                
                model.DepositAccountID = LoginAccountId;
                _connection.InsertPayment(model);

                //  Payments Receipt details from client By Tahir Hussain
                var credit = new VoucherDetails
                {
                    AccountID = AccountId,
                    Remarks = $"Receive Payment From client {dto.ClientId} and paid to  company {AccountId}",
                    VoucherID = head.VoucherID,
                    ProcessID = 0,
                    Debit_Amount = 0,
                    Credit_Amount = (decimal?)dto.ReceiptAmount,
                    BankBranch = "N/A",
                    Cheque_Date = BusinessManager.DateTimeNow(),
                    BranchId = dto.BranchID,
                    Cheque_No = "N/A",
                     Pay_Title = "N/A",
                     ProjectID = -1
                };
                _connection.InsertVoucherDetail(credit);

                var debit = new VoucherDetails
                {
                    AccountID = LoginAccountId,
                    Remarks = $"Receive Payment From Client : {dto.ClientId} ",
                    VoucherID = head.VoucherID,
                    ProcessID = 0,
                    Debit_Amount = (decimal?)dto.ReceiptAmount,
                    Credit_Amount = 0,
                    BankBranch = "N/A",
                    Cheque_Date = BusinessManager.DateTimeNow(),
                    BranchId = dto.BranchID,
                    Cheque_No = "N/A",
                    Pay_Title = "N/A",
                    ProjectID = -1
                };
                _connection.InsertVoucherDetail(debit);
            }
            catch (Exception ex)
            {
                result = ex.ToString();
            }
            return result;
        }

        public decimal ShowCurrentBalace(int ClientId = 0)
        {
            int AccountId = 0;
            int OrganizationID = 0;
            int BranchID = 0;
            decimal Amount = 0;
            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    OrganizationID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    BranchID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}
             OrganizationID = CookieHandler.OrganizationId;
            BranchID = CookieHandler.BranchId;
            using (MyRepository mr = new MyRepository())
            {
                AccountId = mr.GetClientById(ClientId).AccountID;
            }
            using (DbContext context = new SSS_DBEntities())
            {

                Amount = context.Database.SqlQuery<decimal>("GetClientBalance  " + AccountId + "," + BranchID).FirstOrDefault();

            }
            return Math.Round(Amount, 2);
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
            var clients = _uow.ClientDropDownRepository.GetFromProc("ClientDropDown " + OrganizationID + "," + BranchID).ToList();

            List<SelectListItem> clientsList = new SelectList(clients, "Clients_ID", "Title").ToList();

            // Create a new SelectListItem for the "Select Item" option
            SelectListItem selectItem = new SelectListItem { Text = "Select Client", Value = "0" };

            // Insert the new item at the beginning of the list
            clientsList.Insert(0, selectItem);
            ViewBag.Client = clientsList;
        }
    }
}