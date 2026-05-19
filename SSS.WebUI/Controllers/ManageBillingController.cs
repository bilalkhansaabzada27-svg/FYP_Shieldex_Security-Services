using SSS.Common;
using SSS.Common.DTO;
using SSS.WebUI.Security;
using SSS.EF;
using SSS.Repository.Implementation;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;
//using SSS.Repo.Model.Billing;
using SSS.Repo;
using System.Diagnostics.Contracts;
using Microsoft.Ajax.Utilities;

using SSS.Repo.Model;
using System.IdentityModel.Protocols.WSTrust;
using System.Data.Common;
using System.Diagnostics;
//using SSS.Repo.Model.Billing;

namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageBillingController : Controller
    {
        private readonly UnitOfWork _uow = new UnitOfWork();
        private readonly SSS_DBEntities storeDB = new SSS_DBEntities();
        MyRepository _connection = new MyRepository();
        // GET: ManageBilling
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
            using (MyRepository mr = new MyRepository())
            {
                gl = mr.GetBillingHeads(OrganizationID, BranchID).ToList();
                gl = gl.OrderByDescending(w => w.BillingHead_ID).ToList();
            }

            return View(gl);

            //  var billing = _uow.BillingListRepository.GetFromProc("BillingList " + OrganizationID + "," + BranchID);
            // return View(billing);
        }
        public ActionResult Crud()
        {
            GenerateDTO dto = new GenerateDTO();
            BindDropDown();
            dto.BillFromDate = DateTime.Today.AddDays(2);
            dto.BillToDate = DateTime.Today.AddDays(7);

            return View(dto);
        }
        [HttpPost]
        public string Crud(GenerateDTO dto)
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
            string result = string.Empty;
            var headId = _uow.BillingHeadRepository.Get().Where(a => a.BillingMonth == dto.Month && a.BillingYear == dto.Year).FirstOrDefault();
            if (headId != null)
            {
                storeDB.BillingDelete((int)headId.BillingHead_ID);
            }
            try
            {
                dto.Month = dto.BillFromDate.Month.ToString("D");
                dto.Year = 2024;

                BillingHead head = new BillingHead();
                BillingDetail detail = new BillingDetail();

                //int month = DateTime.ParseExact(dto.Month, "MMM", new CultureInfo("en-US")).Month;
                //DateTime dateFrom = new DateTime(dto.Year, month, 1);
                //DateTime dateTo = dateFrom.AddMonths(1).AddDays(-1);

                DateTime dateFrom = dto.BillFromDate;
                DateTime dateTo = dto.BillToDate;

                head.BillingMonth = dto.Month;
                head.BillingYear = dto.Year;
                head.CreatedDate = BusinessManager.DateTimeNow();
                head.CreatedBy = LoginUserID;
                head.Organization_ID = OrganizationID;
                head.Branch_ID = BranchID;
                head.DueDate = BusinessManager.DateTimeNow().AddDays(10);

                SSS.Repo.Model.Billing.BillingHead bh = new Repo.Model.Billing.BillingHead();
                bh.DueDate = head.DueDate;
                bh.Branch_ID = BranchID;
                bh.Organization_ID = head.Organization_ID;
                bh.CreatedBy = head.CreatedBy;
                bh.CreatedDate = head.CreatedDate;
                bh.BillingYear = head.BillingYear;
                bh.BillingMonth = head.BillingMonth;
                bh.BillFromDate = dto.BillFromDate;
                bh.BillToDate = dto.BillToDate;
                var Days = (bh.BillToDate - bh.BillFromDate).Days;
                Days = Days + 1;
              //  var contract = _uow.ClientContratListForBillingRepository.GetFromProc("ClientContratListForBilling " + OrganizationID + "," + BranchID + ",'" + dateFrom + "','" + dateTo + "'").ToList();
                MyRepository r2 = new MyRepository();
                var contract2 = r2.GetClientContractsForBilling(OrganizationID, BranchID, dateFrom, dateTo);
                // if no contract - then no need to create billing

                using (MyRepository r = new MyRepository())
                {
                    if (contract2.Any())
                    {
                        head.BillingHead_ID = r.AddBillingHead(bh);

                    }
                    else
                    {
                        //  return RedirectToAction.ac 
                        result = "Please create Contract before Generating the Invoice.";
                        return result;
                    }
                }
                //Voucher Head Entry to manage clients accounts/balance and track transactions
                VoucherHead VchrHead = new VoucherHead();
                VchrHead.BranchID = BranchID;
                VchrHead.EntryDate = DateTime.Now;
                VchrHead.EntryUserID = LoginUserID;
                VchrHead.ModifyDate = DateTime.Now;
                VchrHead.OrganizationID = OrganizationID;
                VchrHead.Reference = "Generate Bill";

                VchrHead.Voucher_Date = BusinessManager.DateTimeNow();
                VchrHead.Voucher_No = "JV-" + Guid.NewGuid().ToString();
                //Voucehr Type Id 1 is for Journal Voucher
                VchrHead.Voucher_Type_ID = 1;
                VchrHead.ProcessID = (int?)head.BillingHead_ID;
                _uow.VoucherHeadRepository.Insert(VchrHead);
                _uow.Save();

                //_uow.BillingHeadRepository.Insert(head);
                //_uow.Save();

                foreach (var item in contract2)
                {
                    long contractid = item.Clients_Contract_ID;

                    MyRepository mr2 = new MyRepository();

                    var clientContractDEtails = mr2.GetAllContactsDetails(contractid);

                  
                    int count = 0;
                    int fromCount = 0;
                    int toCount = 0;
                    int monthDays = 0;
                    monthDays = Convert.ToInt32(dateTo.Day);
                    if (item.StartingDate >= dateFrom && item.EndingDate >= dateTo)
                    {
                        fromCount = Convert.ToInt32(item.StartingDate.Day);
                        toCount = Convert.ToInt32(dateTo.Day) + 1;
                        count = toCount - fromCount;
                    }
                    else
                    if (item.EndingDate <= dateTo && item.StartingDate <= dateFrom)
                    {
                        count = Convert.ToInt32(item.EndingDate.Day);
                    }
                    else
                    if (item.StartingDate >= dateFrom && item.EndingDate <= dateTo)
                    {
                        fromCount = Convert.ToInt32(item.StartingDate.Day);
                        toCount = Convert.ToInt32(item.EndingDate.Day);
                        count = toCount - fromCount;
                    }
                    else
                    {
                        count = Convert.ToInt32(dateTo.Day);
                    }
                    detail.BillingHead_ID = head.BillingHead_ID;
                    detail.Client_ID = item.Clients_ID;
                    detail.GST = item.GST;
                    detail.NumberOfGuardsInDay = item.NumberOfGuardsInDay;
                    detail.NumberOfGuardsInNight = item.NumberOfGuardsInNight;
                    detail.WithHoldTax = item.WithHoldTax;

                    detail.FederalTax = item.FederalTax;
                    detail.StateTax = item.StateTax;
                    detail.CityTax = item.CityTax;

                    //  detail.WithHoldTax = item.city;

                    detail.TaxType = item.TaxType;
                    detail.NoOfArmyFemaleGuardDay = item.NoOfArmyFemaleGuardDay;
                    detail.NoOfArmyFemaleGuardNight = item.NoOfArmyFemaleGuardNight;
                    detail.NoOfArmyMaleGuardDay = item.NoOfArmyMaleGuardDay;
                    detail.NoOfArmyMaleGuardNight = item.NoOfArmyMaleGuardNight;
                    detail.NoOfCivilFemaleGuardDay = item.NoOfCivilFemaleGuardDay;
                    detail.NoOfCivilFemaleGuardNight = item.NoOfCivilFemaleGuardNight;
                    detail.NoOfCivilMaleGuardDay = item.NoOfCivilMaleGuardDay;
                    detail.NoOfCivilMaleGuardNight = item.NoOfCivilMaleGuardNight;
                    detail.NoOfSupervisorFemaleGuardDay = item.NoOfSupervisorFemaleGuardDay;
                    detail.NoOfSupervisorFemaleGuardNight = item.NoOfSupervisorFemaleGuardNight;
                    detail.NoOfSupervisorMaleGuardDay = item.NoOfSupervisorMaleGuardDay;
                    detail.NoOfSupervisorMaleGuardNight = item.NoOfSupervisorMaleGuardNight;

                    detail.NoOfShiftsArmyFemaleDay = ShiftCount(item.ArmyFemaleGuardRateDay, count) * detail.NoOfArmyFemaleGuardDay;
                    detail.RateArmyFemaleDay = item.ArmyFemaleGuardRateDay / monthDays;

                    detail.NoOfShiftsArmyFemaleNight = ShiftCount(item.ArmyFemaleGuardRateDay, count) * detail.NoOfArmyFemaleGuardNight;
                    detail.RateArmyFemaleNight = item.ArmyFemaleGuardRateNight / monthDays;

                    detail.NoOfShiftsArmyMaleDay = ShiftCount(item.ArmyMaleGuardRateDay, count) * detail.NoOfArmyMaleGuardDay;
                    detail.RateArmyMaleDay = item.ArmyMaleGuardRateDay / monthDays;

                    detail.NoOfShiftsArmyMaleNight = ShiftCount(item.ArmyMaleGuardRateNight, count) * detail.NoOfArmyMaleGuardNight;
                    detail.RateArmyMaleNight = item.ArmyMaleGuardRateNight / monthDays;

                    detail.NoOfShiftsCivilFemaleDay = ShiftCount(item.CivilFemaleGuardRateDay, count) * detail.NoOfCivilFemaleGuardDay;
                    detail.RateCivilFemaleDay = item.CivilFemaleGuardRateDay / monthDays;

                    detail.NoOfShiftsCivilFemaleNight = ShiftCount(item.CivilFemaleGuardRateNight, count) * detail.NoOfCivilFemaleGuardNight;
                    detail.RateCivilFemaleNight = item.CivilFemaleGuardRateNight / monthDays;

                    detail.NoOfShiftsCivilMaleDay = ShiftCount(item.CivilMaleGuardRateDay, count) * detail.NoOfCivilMaleGuardDay;
                    detail.RateCivilMaleDay = item.CivilMaleGuardRateDay / monthDays;

                    detail.NoOfShiftsCivilMaleNight = ShiftCount(item.CivilMaleGuardRateNight, count) * detail.NoOfCivilMaleGuardNight;
                    detail.RateCivilMaleNight = item.CivilMaleGuardRateNight / monthDays;

                    detail.NoOfShiftsSupervisorFemaleDay = ShiftCount(item.SupervisorFemaleGuardRateDay, count) * detail.NoOfSupervisorFemaleGuardDay;
                    detail.RateSupervisorFemaleDay = item.SupervisorFemaleGuardRateDay / monthDays;

                    detail.NoOfShiftsSupervisorFemaleNight = ShiftCount(item.SupervisorFemaleGuardRateNight, count) * detail.NoOfSupervisorFemaleGuardNight;
                    detail.RateSupervisorFemaleNight = item.SupervisorFemaleGuardRateNight / monthDays;

                    detail.NoOfShiftsSupervisorMaleDay = ShiftCount(item.SupervisorMaleGuardRateDay, count) * detail.NoOfSupervisorMaleGuardDay;
                    detail.RateSupervisorMaleDay = item.SupervisorMaleGuardRateDay / monthDays;

                    detail.NoOfShiftsSupervisorMaleNight = ShiftCount(item.SupervisorMaleGuardRateNight, count) * detail.NoOfSupervisorMaleGuardNight;
                    detail.RateSupervisorMaleNight = item.SupervisorMaleGuardRateNight / monthDays;

                    detail.NetTotal = Convert.ToDecimal(
                    (detail.RateArmyFemaleDay * detail.NoOfShiftsArmyFemaleDay) +
                    (detail.RateArmyFemaleNight * detail.NoOfShiftsArmyFemaleNight) +
                    (detail.RateArmyMaleDay * detail.NoOfShiftsArmyMaleDay) +
                    (detail.RateArmyMaleNight * detail.NoOfShiftsArmyMaleNight) +
                    (detail.RateCivilFemaleDay * detail.NoOfShiftsCivilFemaleDay) +
                    (detail.RateCivilFemaleNight * detail.NoOfShiftsCivilFemaleNight) +
                    (detail.RateCivilMaleDay * detail.NoOfShiftsCivilMaleDay) +
                    (detail.RateCivilMaleNight * detail.NoOfShiftsCivilMaleNight) +
                    (detail.RateSupervisorFemaleDay * detail.NoOfShiftsSupervisorFemaleDay) +
                    (detail.RateSupervisorFemaleNight * detail.NoOfShiftsSupervisorFemaleNight) +
                    (detail.RateSupervisorMaleDay * detail.NoOfShiftsSupervisorMaleDay) +
                    (detail.RateSupervisorMaleNight * detail.NoOfShiftsSupervisorMaleNight));

                    detail.GrandTotalWithTax = TaxTotal(detail.NetTotal, item.WithHoldTax, item.GST, item.TaxType);
                    //_uow.BillingDetailRepository.Insert(detail);
                    //_uow.Save();

                    // save billing items


                 
               
                    decimal grandTotal = 0;
                    foreach (var itemb in clientContractDEtails)
                    {
                        decimal UnitPrice = 0;
                        decimal TotalAmount = 0;
                        decimal SubTotal = 0;
                        decimal TotalTax = 0;
                        using (MyRepository mrd = new MyRepository())
                        {
                            SSS.Repo.Model.Billing.BillingDetail bd = new SSS.Repo.Model.Billing.BillingDetail();

                            bd.BillingHead_ID = detail.BillingHead_ID;
                            bd.Client_ID = detail.Client_ID;
                            bd.GST = detail.GST;
                            bd.WithHoldTax = detail.WithHoldTax;
                            bd.FederalTax = detail.FederalTax;
                            bd.StateTax = (decimal)detail.StateTax;
                            bd.CityTax = detail.CityTax;

                            //   bd.CityTax = detail.city;

                            decimal totatax = 0;
                            totatax =Convert.ToDecimal(detail.WithHoldTax)+ Convert.ToDecimal(detail.CityTax) + Convert.ToDecimal(detail.FederalTax) + Convert.ToDecimal(detail.StateTax);
                            

                            bd.TaxType = detail.TaxType;
                            bd.GuardTypeId = itemb.GuardTypeId;
                            bd.ShiftTypeId = itemb.ShiftTypeId;
                            bd.NumberofGuards = itemb.NumberofGuards;
                            bd.Gender = itemb.Gender;
                            bd.HourlyRate = itemb.HourlyRate;
                             UnitPrice = CalculateUnitPrice((decimal)bd.HourlyRate);
                             TotalAmount = CalculateTotalAmount(UnitPrice, (int)bd.NumberofGuards, Days);
                            SubTotal += TotalAmount;
                            decimal calculatedTax = BusinessManager.CalculateTax(SubTotal, (decimal)totatax);
                            grandTotal += SubTotal + calculatedTax;

                            mrd.AddBillingDetail(bd);



                        }
                    }
                    //Voucher Details holds the VoucherHead Id and voucherDetail hold all Transactions History 
                    //Credit/Debit History
                    VoucherDetails voucherDetail = CreateVoucherDetail((int)detail.Client_ID, grandTotal, VchrHead.VoucherID, (int)VchrHead.ProcessID, BranchID);
                    _connection.InsertVoucherDetail(voucherDetail);
                    //  AddBillingDetail(BillingDetail billingDetail)

                }

            }
            catch (Exception ex)
            {
                result = ex.ToString();
            }
            return result;
        }



        public ActionResult Edit(int id = 0)
        {
            BillingDetail billing = new BillingDetail();
            if (id > 0)
            {
                billing = _uow.BillingDetailRepository.GetByID(id);
            }
            BindDropDown();
            return View(billing);
        }
        [HttpPost]
        public string Edit(BillingDetail detail)
        {
            string result = string.Empty;
            try
            {
                detail.NetTotal = Convert.ToDecimal(
(detail.RateArmyFemaleDay * detail.NoOfShiftsArmyFemaleDay) +
(detail.RateArmyFemaleNight * detail.NoOfShiftsArmyFemaleNight) +
(detail.RateArmyMaleDay * detail.NoOfShiftsArmyMaleDay) +
(detail.RateArmyMaleNight * detail.NoOfShiftsArmyMaleNight) +
(detail.RateCivilFemaleDay * detail.NoOfShiftsCivilFemaleDay) +
(detail.RateCivilFemaleNight * detail.NoOfShiftsCivilFemaleNight) +
(detail.RateCivilMaleDay * detail.NoOfShiftsCivilMaleDay) +
(detail.RateCivilMaleNight * detail.NoOfShiftsCivilMaleNight) +
(detail.RateSupervisorFemaleDay * detail.NoOfShiftsSupervisorFemaleDay) +
(detail.RateSupervisorFemaleNight * detail.NoOfShiftsSupervisorFemaleNight) +
(detail.RateSupervisorMaleDay * detail.NoOfShiftsSupervisorMaleDay) +
(detail.RateSupervisorMaleNight * detail.NoOfShiftsSupervisorMaleNight));
                detail.GrandTotalWithTax = TaxTotal(detail.NetTotal, detail.WithHoldTax.Value, detail.GST.Value, detail.TaxType);
                _uow.BillingDetailRepository.Update(detail);
                _uow.Save();
            }
            catch (Exception ex)
            {
                result = ex.ToString();
            }
            return result;
        }
        public int ShiftCount(decimal rate, int count)
        {
            int result = 0;
            if (rate > 0)
            {
                result = count;
            }
            else
            {
                result = 0;
            }
            return result;
        }
        public decimal TaxTotal(decimal total, decimal withHold, decimal gst, string taxType)
        {
            decimal result = 0;

            if (taxType == "PKR")
            {
                result = total + withHold + gst;
            }
            else
            {
                var percentGST = (total / 100) * gst;
                decimal totalTaxAmount = total + percentGST;
                var percentWithHold = (totalTaxAmount / 100) * withHold;
                result = totalTaxAmount + percentWithHold;
            }
            return result;
        }
        public ActionResult BillingDetail(int id = 0)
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
            var billingDetails = _uow.BillingMasterDetailHeadIDRepository.GetFromProc("BillingMasterDetailHeadID " + id + "," + OrganizationID + "," + BranchID);

            billingDetails = billingDetails.DistinctBy(w => w.Client_ID).ToList();

            return View(billingDetails);
        }

        public ActionResult BillingPrintV2(int BillingHead_ID, int Client_ID)
        {
            if (Client_ID == null)
            {
                Client_ID = 0;
            }
            List<SSS.Repo.Model.Billing.BillingDetailViewModel> bd = new List<Repo.Model.Billing.BillingDetailViewModel>();

            using (MyRepository my = new MyRepository())
            {
                bd = my.GetBillingDetailsByClientAndBillingHead(Client_ID, BillingHead_ID).ToList();
            }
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
            //var printBilling = _uow.BillingPrintRepository.GetFromProc("BillingPrint " + id + "," + OrganizationID + "," + BranchID).FirstOrDefault();
            //return View(printBilling);

            return View(bd);

        }

        public ActionResult BillingPrintV3(int BillingHead_ID, int Client_ID)
        {
            List<SSS.Repo.Model.Billing.BillingDetailViewModel> bd = new List<Repo.Model.Billing.BillingDetailViewModel>();

            using (MyRepository my = new MyRepository())
            {
                bd = my.GetBillingDetailsByClientAndBillingHead(Client_ID, BillingHead_ID).ToList();
            }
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
            //var printBilling = _uow.BillingPrintRepository.GetFromProc("BillingPrint " + id + "," + OrganizationID + "," + BranchID).FirstOrDefault();
            //return View(printBilling);

            return View(bd);

        }

        public ActionResult BillingPrint(int id = 0)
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
            var printBilling = _uow.BillingPrintRepository.GetFromProc("BillingPrint " + id + "," + OrganizationID + "," + BranchID).FirstOrDefault();
            return View(printBilling);
        }
        VoucherDetails CreateVoucherDetail(int clientId, decimal grandTotal, int voucherId, int processId, int BranchID)
        {
            int accountId = GetAccountIdByClientId(clientId);

            return new VoucherDetails
            {
                AccountID = accountId,
                Remarks = $" Billing, for Client Id {clientId}",
                VoucherID = voucherId,
                ProcessID = processId,
                Debit_Amount = grandTotal,
                Credit_Amount = 0,
                BankBranch = "N/A",
                Cheque_Date = DateTime.Now,
                Cheque_No = "N/A",
                BranchId= BranchID,
                Pay_Title = "N/A",
                ProjectID = -1
            };
        }
        int GetAccountIdByClientId(int clientId)
        {
            using (var mrd = new MyRepository())
            {
                var client = mrd.GetClientById(clientId);
                return client?.AccountID ?? 0;
            }
        }
        decimal CalculateUnitPrice(decimal hourlyRate)
        {
            return hourlyRate * 8;
        }

        decimal CalculateTotalAmount(decimal unitPrice, int numberOfGuards, int numberOfDays)
        {
            return unitPrice * numberOfGuards * numberOfDays;
        }
        private void BindDropDown()
        {
            ViewBag.Years = Enumerable.Range(DateTime.Now.Year, 4);
            SystemLookUpRepository _lookUpRepository = new SystemLookUpRepository();
            var month = new SelectList(_lookUpRepository.GetMonthName(), "Title", "Title").ToList();
            ViewBag.Months = month;
            var tax = new SelectList(_lookUpRepository.GetTaxList(), "Title", "Title").ToList();
            ViewBag.TaxLists = tax;

        }
    }
}