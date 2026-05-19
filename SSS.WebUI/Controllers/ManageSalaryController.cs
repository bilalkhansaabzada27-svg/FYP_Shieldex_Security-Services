using SSS.Common;
using SSS.Common.DTO;
using SSS.EF;
using SSS.Repo;
using SSS.Repo.AdminDTO;
using SSS.Repo.Model;
using SSS.Repository.Implementation;
using SSS.WebUI.Security;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Globalization;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Web;
using System.Web.Mvc;

namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageSalaryController : Controller
    {
        private readonly UnitOfWork _uow = new UnitOfWork();
        private readonly SSS_DBEntities storeDB = new SSS_DBEntities();
        SalaryRepository _salaryCconnection = new SalaryRepository();
        MyRepository _connection = new MyRepository();
        // GET: ManageSalary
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
            //var salary = _uow.SalaryListRepository.GetFromProc("SalaryList " + OrganizationID + "," + BranchID);
            var salary = _salaryCconnection.GetSalaryListDatewise(OrganizationID, BranchID);
            return View(salary);
        }

        static List<Tuple<DateTime, DateTime>> GetWeeklyPeriods(int year, int month)
        {
            List<Tuple<DateTime, DateTime>> periods = new List<Tuple<DateTime, DateTime>>();
            DateTime startDate = new DateTime(year, month, 1);
            DateTime endDate = startDate.AddDays(6 - (int)startDate.DayOfWeek);

            while (startDate.Month == month)
            {
                periods.Add(new Tuple<DateTime, DateTime>(startDate, endDate));
                startDate = endDate.AddDays(1);
                endDate = startDate.AddDays(6);
                if (endDate.Month != month)
                {
                    endDate = new DateTime(year, month, DateTime.DaysInMonth(year, month));
                }
            }
            return periods;
        }

        static List<Tuple<DateTime, DateTime>> GetBiweeklyPeriods(int year, int month)
        {
            List<Tuple<DateTime, DateTime>> periods = new List<Tuple<DateTime, DateTime>>();
            DateTime startDate = new DateTime(year, month, 1);
            DateTime endDate = startDate.AddDays(13);

            while (startDate.Month == month)
            {
                periods.Add(new Tuple<DateTime, DateTime>(startDate, endDate));
                startDate = endDate.AddDays(1);
                endDate = startDate.AddDays(13);
                if (endDate.Month != month)
                {
                    endDate = new DateTime(year, month, DateTime.DaysInMonth(year, month));
                }
            }
            return periods;
        }

        static Tuple<DateTime, DateTime> FindCurrentPeriod(DateTime currentDate, List<Tuple<DateTime, DateTime>> periods)
        {
            foreach (var period in periods)
            {
                if (currentDate >= period.Item1 && currentDate <= period.Item2)
                {
                    return period;
                }
            }
            return null; // Should not happen if periods are correctly calculated
        }

        //static int GetMonthNumber(string monthAbbreviation)
        //{
        //    Dictionary<string, int> monthMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        //    {
        //        { "Jan", 1 },{ "Feb", 2 },{ "Mar", 3 },{ "Apr", 4 },{ "May", 5 },{ "Jun", 6 },{ "Jul", 7 },{ "Aug", 8 },{ "Sep", 9 },{ "Oct", 10 },{ "Nov", 11 },{ "Dec", 12 }
        //    };

        //    if (monthMap.TryGetValue(monthAbbreviation, out int monthNumber))
        //    {
        //        return monthNumber;
        //    }
        //    else
        //    {
        //        throw new ArgumentException("Invalid month abbreviation");
        //    }
        //}

        public static string GetMonthAbbreviation(int monthNumber)
        {
            if (monthNumber < 1 || monthNumber > 12)
            {
                throw new ArgumentOutOfRangeException(nameof(monthNumber), "Month number must be between 1 and 12.");
            }

            string[] monthAbbreviations =
            {
                "Jan", "Feb", "Mar", "Apr", "May", "Jun",
                "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"
            };

            return monthAbbreviations[monthNumber - 1];
        }

        static DateTime GetDateTimeFromComponents(string weekday, int monthNumber, int year)
        {
            // Validate the weekday name
            if (!Enum.TryParse<DayOfWeek>(weekday, true, out DayOfWeek dayOfWeek))
            {
                throw new ArgumentException("Invalid weekday name");
            }

            // Create the first day of the given month and year
            DateTime firstDayOfMonth = new DateTime(year, monthNumber, 1);

            // Find the first occurrence of the specified weekday in the month
            DateTime firstOccurrence = firstDayOfMonth.AddDays((7 + dayOfWeek - firstDayOfMonth.DayOfWeek) % 7);

            return firstOccurrence;
        }

        public ActionResult Crud()
        {
            GenerateDTO dto = new GenerateDTO();  
            BindDropDown();
            dto.SalaryFromDate = DateTime.Today;
            dto.SalaryToDate = DateTime.Today.AddDays(7);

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
            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    OrganizationID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}

            //int BranchID = 0;
            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    BranchID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            int LoginUserID = Convert.ToInt32(CookieHandler.LoginUserId);
            //int monthNumber = GetMonthNumber(dto.Month);
            //int currentYear = dto.Year;
            //string weekday = dto.Day;

            //int monthNumber = dto.SalaryDate.Month;
            //string monthAbbr = GetMonthAbbreviation(monthNumber);
            //int currentYear = dto.SalaryDate.Year;
            //string weekday = dto.SalaryDate.DayOfWeek.ToString();

            int monthNumberFrom = dto.SalaryFromDate.Month;
            int monthNumberTo = dto.SalaryToDate.Month;
            string monthAbbrFrom = GetMonthAbbreviation(monthNumberFrom);
            string monthAbbrTo = GetMonthAbbreviation(monthNumberTo);
            int currentYear = dto.SalaryFromDate.Year;

            string result = string.Empty;
            var headIdFrom = _uow.SalaryHeadRepository.Get().Where(a => a.SalaryMonth == monthAbbrFrom && a.SalaryYear == currentYear).FirstOrDefault();
            if (headIdFrom != null)
            {
                storeDB.SalaryDelete(headIdFrom.SalaryHead_ID);
            }

            if (monthNumberFrom != monthNumberTo)
            {
                var headIdTo = _uow.SalaryHeadRepository.Get().Where(a => a.SalaryMonth == monthAbbrTo && a.SalaryYear == currentYear).FirstOrDefault();
                if (headIdTo != null)
                {
                    storeDB.SalaryDelete(headIdTo.SalaryHead_ID);
                }
            }

            //DateTime currentDate = GetDateTimeFromComponents(weekday, monthNumber, currentYear);

            // Calculate weekly periods
            //List<Tuple<DateTime, DateTime>> weeklyPeriods = GetWeeklyPeriods(currentYear, monthNumber);

            // Calculate biweekly periods
            //List<Tuple<DateTime, DateTime>> biweeklyPeriods = GetBiweeklyPeriods(currentYear, monthNumber);

            // Find the current weekly period
            //var currentWeeklyPeriod = FindCurrentPeriod(dto.SalaryDate, weeklyPeriods);

            // Find the current biweekly period
            //var currentBiweeklyPeriod = FindCurrentPeriod(dto.SalaryDate, biweeklyPeriods);

            try
            {
                //SalaryHead head = new SalaryHead();
                SalaryHeadDto head = new SalaryHeadDto();

                // Old Monthly Date Range
                //int month = DateTime.ParseExact(dto.Month, "MMM", new CultureInfo("en-US")).Month;
                //DateTime dateFrom = new DateTime(dto.Year, month, 1);
                //DateTime dateTo = dateFrom.AddMonths(1).AddDays(-1);

                //New weekly daterange
                //DateTime dateFrom = DateTime.Now;
                //DateTime dateTo = dateFrom.AddDays(13);
                //if (dto.Period == "Weekly")
                //{
                //    dateFrom = currentWeeklyPeriod.Item1;
                //    dateTo = currentWeeklyPeriod.Item2;
                //}
                //else if (dto.Period == "Bi-Weekly")
                //{
                //    dateFrom = currentBiweeklyPeriod.Item1;
                //    dateTo = currentBiweeklyPeriod.Item2;
                //}

                //int count = Convert.ToInt32(dateTo.Day) - Convert.ToInt32(dateFrom.Day);
                int count = Convert.ToInt32(dto.SalaryToDate.Day) - Convert.ToInt32(dto.SalaryFromDate.Day);
                head.BranchId = BranchID;
                head.CreatedBy = LoginUserID;
                head.CreatedDate = BusinessManager.DateTimeNow();
                head.OrganizationId = OrganizationID;
                //head.SalaryMonth = monthAbbr;
                head.SalaryMonth = monthAbbrFrom;
                head.SalaryYear = currentYear;
                //head.SalaryDateFrom = dateFrom;
                //head.SalaryDateTo = dateTo;
                head.SalaryDateFrom = dto.SalaryFromDate;
                head.SalaryDateTo = dto.SalaryToDate;
                //Guard Salary Head Entry
                Int32 newSalaryHeadId = _salaryCconnection.InsertSalaryHead(head);

                //Voucher Head Entry By Tahir Hussain
                var VoucherHead = new VoucherHead();
                VoucherHead.BranchID = BranchID;
                VoucherHead.OrganizationID = OrganizationID;
                VoucherHead.Voucher_Date = BusinessManager.DateTimeNow();
                var Prefix = "SRV" + "-" + DateTime.Now.ToString("yyMM");
                VoucherHead.Voucher_No = Prefix + Guid.NewGuid();
                VoucherHead.Voucher_Type_ID = 2;
                VoucherHead.Reference = $"Salary Receipt assiciated with SalaryHeadId {newSalaryHeadId}";
                VoucherHead.EntryDate = BusinessManager.DateTimeNow();
                VoucherHead.ModifyDate = BusinessManager.DateTimeNow();
                //Set ProcessId as SalaryHeadId
                VoucherHead.ProcessID = newSalaryHeadId;
                VoucherHead.EntryUserID = LoginUserID;
                VoucherHead.IsOpening = false;
                VoucherHead.Checked = false;
                VoucherHead.Posted = false;
                VoucherHead.Discountamount = 0;
                VoucherHead.ModifyDate = BusinessManager.DateTimeNow();
                VoucherHead.Voucher_Date = BusinessManager.DateTimeNow();


                _uow.VoucherHeadRepository.Insert(VoucherHead);
                _uow.Save();
                // List of all active guards under Org & Branch 
                var allGuards = _salaryCconnection.GetGuardsListWithPayInfo(OrganizationID, BranchID);
                //var allGuards  = _uow.GuardsListRepository.GetFromProc("GuardsList " + OrganizationID + "," + BranchID);

                // List of Attendence with given date range and under Org & Branch
                //var guardsAttendence = _uow.GuardsListForSalaryRepository.GetFromProc("GuardsListForSalary " + OrganizationID + "," + BranchID + ",'" + dateFrom + "','" + dateTo + "'").ToList();
                var guardsAttendence = _uow.GuardsListForSalaryRepository.GetFromProc("GuardsListForSalary " + OrganizationID + "," + BranchID + ",'" + dto.SalaryFromDate + "','" + dto.SalaryToDate + "'").ToList();

                foreach (var item in allGuards)
                {
                    SalaryDetail detail = new SalaryDetail();
                    int GuardAccountId = 0;
                    // Fetch specific current guard attendence list from previous All attendence list against daterange
                    var listOfPresentGuards = guardsAttendence.Where(a => a.Guards_ID == item.GuardID && a.AttendanceStatus_ID == (int)EnumAttendanceStatus.Present || a.ReplacedGuard_ID == item.GuardID && a.AttendanceStatus_ID == (int)EnumAttendanceStatus.Absent).ToList();
                    var guardInfo = _uow.GuardRepository.GetByID(item.GuardID);
                    if (guardInfo != null)
                    {
                        GuardAccountId = guardInfo.Account_ID;
                    }
                    if (listOfPresentGuards.Count() > 0)
                    {
                        // Fetching current guards shift count within this given daterange
                        //int shiftCount = _salaryCconnection.GetGuardShiftCount(dateFrom, dateTo, item.GuardID);
                        int shiftCount = _salaryCconnection.GetGuardShiftCount(dto.SalaryFromDate, dto.SalaryToDate, item.GuardID);

                        int totalShiftHours = shiftCount * 8;
                        decimal ratePerHour = 0;

                        if (item.SalaryType.ToUpper() == "Fixed Pay".ToUpper())
                        {
                            ratePerHour = item.Pay / totalShiftHours;
                            detail.GuardPay = item.Pay;
                        }
                        else if (item.SalaryType.ToUpper() == "Hourly".ToUpper())
                        {
                            if (item.EubiRate != null)
                            {
                                ratePerHour = (decimal)item.EubiRate;
                            }
                            detail.GuardPay = item.EubiRate * totalShiftHours;
                        }
                        else
                        {
                            // Default Pay is Hourly
                            if (item.EubiRate != null)
                            {
                                ratePerHour = (decimal)item.EubiRate;
                            }
                            detail.GuardPay = item.EubiRate * totalShiftHours;
                        }

                        decimal salaryOfShifts = 0;
                        detail.Guard_ID = item.GuardID;
                        detail.SalaryHead_ID = newSalaryHeadId;

                        // Old Work
                        //detail.RatePerShift = item.Pay / count;
                        //detail.RatePerHour = detail.RatePerShift / 4;
                        //detail.NoOfShifts = listOfPresentGuards.Count();
                        //detail.GuardPay = item.Pay;

                        // New Work
                        detail.RatePerShift = ratePerHour * 8;
                        detail.RatePerHour = ratePerHour;
                        detail.NoOfShifts = shiftCount;

                        detail.DailyCash = 0;
                        detail.DailyCashShift = 0;
                        detail.DailyRate = 0;
                        detail.DailyRateShift = 0;
                        detail.ReplacementShift = 0;
                        detail.ReplacementCash = 0;
                        detail.CashReplacementShift = 0;
                        detail.CashReplacementCash = 0;
                        detail.OverTimeHrs = 0;
                        detail.OverTimeCash = 0;
                        detail.CashOTHours = 0;
                        detail.CashOT = 0;

                        // Old Coding Commented by Usman on 22-June-2024
                        //foreach (var rate in listOfPresentGuards)
                        //{
                        //    // Unpaid Presents
                        //    if (rate.CashDaily == 0 && rate.ReplacedGuard_ID == 0 && rate.RateDaily == 0)
                        //    {
                        //        salaryOfShifts = salaryOfShifts + detail.RatePerShift;
                        //    }
                        //    else if(rate.CashDaily == 0 && rate.ReplacedGuard_ID == 0 && rate.RateDaily > 0)
                        //    {
                        //        detail.DailyRateShift = detail.DailyRateShift + 1;
                        //        detail.DailyRate = detail.DailyRate + rate.RateDaily;
                        //        salaryOfShifts = salaryOfShifts + rate.RateDaily;
                        //    }
                        //    // paid presents
                        //    else if (rate.CashDaily > 0 && rate.ReplacedGuard_ID == 0)
                        //    {
                        //        detail.DailyCashShift = detail.DailyCashShift + 1;
                        //        detail.DailyCash = detail.DailyCash + rate.CashDaily;
                        //    }
                        //    // Unpaid replacement 
                        //    else if(rate.ReplacedGuard_ID > 0 && rate.ReplacedCashPaidAgree > 0)
                        //    {
                        //        detail.ReplacementCash = detail.ReplacementCash + rate.ReplacedCashPaidAgree;
                        //        detail.ReplacementShift = detail.ReplacementShift + 1;
                        //        salaryOfShifts = salaryOfShifts + rate.ReplacedCashPaidAgree;
                        //    }else if(rate.ReplacedGuard_ID > 0 && rate.ReplacedCashPaidAgree == 0 && rate.ReplacedCashPaid == 0)
                        //    {
                        //        detail.ReplacementCash = detail.ReplacementCash + detail.RatePerShift;
                        //        detail.ReplacementShift = detail.ReplacementShift + 1;
                        //        salaryOfShifts = salaryOfShifts + detail.RatePerShift;
                        //    }
                        //    // paid replacement
                        //    else if (rate.ReplacedGuard_ID > 0 && rate.ReplacedCashPaid > 0)
                        //    {
                        //        detail.CashReplacementCash = detail.CashReplacementCash + rate.ReplacedCashPaid;
                        //        detail.CashReplacementShift = detail.CashReplacementShift + 1;
                        //    }
                        //    //unpaid overtime
                        //    if (rate.OTHours > 0 && rate.RateOT > 0 && rate.ReplacedGuard_ID == 0)
                        //    {
                        //        detail.CashOTHours = detail.CashOTHours + rate.OTHours;
                        //        detail.CashOT = detail.CashOT + (rate.OTHours * rate.RateOT);
                        //        salaryOfShifts = salaryOfShifts + (rate.OTHours * rate.RateOT);
                        //    }
                        //    else if (rate.RateOT == 0 && rate.OTHours > 0 && rate.CashOT == 0)
                        //    {
                        //        detail.CashOTHours = detail.CashOTHours + rate.OTHours;
                        //        detail.CashOT = detail.CashOT + (rate.OTHours * detail.RatePerHour);
                        //        salaryOfShifts = salaryOfShifts + (rate.OTHours * detail.RatePerHour);
                        //    }
                        //    // paid overtime
                        //    else if(rate.OTHours > 0 && rate.CashOT > 0)
                        //    {
                        //        detail.OverTimeHrs = detail.OverTimeHrs + rate.OTHours;
                        //        detail.OverTimeCash = detail.OverTimeCash + (rate.OTHours* rate.CashOT);
                        //    }
                        //}
                        // Old Coding Commented by Usman on 22-June-2024



                        // New Coding by Usman on 22-June-2024

                        foreach (var rate in listOfPresentGuards)
                        {
                            if (rate.ReplacedGuard_ID == 0 && rate.OTHours == 0)
                            {
                                salaryOfShifts = salaryOfShifts + detail.RatePerShift;
                            }
                            // Unpaid replacement 
                            else if (rate.ReplacedGuard_ID > 0 && rate.ReplacedCashPaidAgree > 0)
                            {
                                detail.ReplacementCash = detail.ReplacementCash + rate.ReplacedCashPaidAgree;
                                detail.ReplacementShift = detail.ReplacementShift + 1;
                                salaryOfShifts = salaryOfShifts + rate.ReplacedCashPaidAgree;
                            }
                            else if (rate.ReplacedGuard_ID > 0 && rate.ReplacedCashPaidAgree == 0 && rate.ReplacedCashPaid == 0)
                            {
                                detail.ReplacementCash = detail.ReplacementCash + detail.RatePerShift;
                                detail.ReplacementShift = detail.ReplacementShift + 1;
                                salaryOfShifts = salaryOfShifts + detail.RatePerShift;
                            }
                            // paid replacement
                            else if (rate.ReplacedGuard_ID > 0 && rate.ReplacedCashPaid > 0)
                            {
                                detail.CashReplacementCash = detail.CashReplacementCash + rate.ReplacedCashPaid;
                                detail.CashReplacementShift = detail.CashReplacementShift + 1;
                            }
                            //unpaid overtime
                            if (rate.OTHours > 0 && rate.RateOT > 0 && rate.ReplacedGuard_ID == 0)
                            {
                                detail.CashOTHours = detail.CashOTHours + rate.OTHours;
                                detail.CashOT = detail.CashOT + (rate.OTHours * rate.RateOT);
                                salaryOfShifts = salaryOfShifts + (rate.OTHours * rate.RateOT);
                            }
                            else if (rate.RateOT == 0 && rate.OTHours > 0 && rate.CashOT == 0)
                            {
                                detail.CashOTHours = detail.CashOTHours + rate.OTHours;
                                detail.CashOT = detail.CashOT + (rate.OTHours * detail.RatePerHour);
                                salaryOfShifts = salaryOfShifts + (rate.OTHours * detail.RatePerHour);
                            }
                            // paid overtime
                            else if (rate.OTHours > 0 && rate.CashOT > 0)
                            {
                                detail.OverTimeHrs = detail.OverTimeHrs + rate.OTHours;
                                detail.OverTimeCash = detail.OverTimeCash + (rate.OTHours * rate.CashOT);
                            }
                        }

                        // New Coding by Usman on 22-June-2024

                        detail.NetTotal = salaryOfShifts + (detail.RatePerHour * detail.NoOfOvertimeHours);
                        _uow.SalaryDetailRepository.Insert(detail);
                        _uow.Save();
                      // Salary Payments By Tahir Hussain
                        var credit = new VoucherDetails
                        {
                            AccountID = GuardAccountId,
                            Remarks = $"Salary Payment From Company {BranchID} and paid to  Guard {GuardAccountId}",
                            VoucherID = VoucherHead.VoucherID,
                            //Set ProcessId as SalaryHeadId
                            ProcessID = newSalaryHeadId,
                            Debit_Amount = (decimal?)detail.NetTotal,
                            Credit_Amount =0, 
                            BankBranch = "N/A",
                            Cheque_Date = BusinessManager.DateTimeNow(),
                            BranchId = BranchID,
                            Cheque_No = "N/A",
                            Pay_Title = "N/A",
                            ProjectID = -1
                        };
                        _connection.InsertVoucherDetail(credit);

                        int DeductedAccountId = 0;
                        using (MyRepository mr = new MyRepository())
                        {

                            var user = mr.GetUsersProfileById(BranchID);
                            if (user != null)
                            {
                                DeductedAccountId = (int)user.Account_ID;
                            }
                        }
                        var debit = new VoucherDetails
                        {
                            AccountID = DeductedAccountId,
                            Remarks = $"Salary Payment By Company {BranchID} and AccountID {DeductedAccountId}",
                            VoucherID = VoucherHead.VoucherID,
                            //Set ProcessId as SalaryHeadId
                            ProcessID = newSalaryHeadId,
                            Debit_Amount = 0,
                            Credit_Amount = (decimal?)detail.NetTotal,
                            BankBranch = "N/A",
                            Cheque_Date = BusinessManager.DateTimeNow(),
                            BranchId = BranchID,
                            Cheque_No = "N/A",
                            Pay_Title = "N/A",
                            ProjectID = -1
                        };
                        _connection.InsertVoucherDetail(debit);
                    }

                }
            }
            catch (Exception ex)
            {
                result = ex.ToString();
            }
            return result;
        }
        public ActionResult SalaryDetail(int id = 0)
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
            var salaryDetails = _uow.SalaryMasterDetailHeadIDRepository.GetFromProc("SalaryMasterDetailHeadID " + id + "," + OrganizationID + "," + BranchID);
            return View(salaryDetails);
        }
        public ActionResult SalaryPrint(int id = 0)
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
            //var printBilling = _uow.SalaryPrintRepository.GetFromProc("SalaryPrint " + id + "," + OrganizationID + "," + BranchID).FirstOrDefault();
            var printBilling = _salaryCconnection.GetSalaryPrintDatewise(id, OrganizationID, BranchID);
            return View(printBilling);
        }
        private void BindDropDown()
        {
            ViewBag.Years = Enumerable.Range(DateTime.Now.Year, 4);
            SystemLookUpRepository _lookUpRepository = new SystemLookUpRepository();
            var day = new SelectList(_lookUpRepository.GetDayName(), "Title", "Title").ToList();
            ViewBag.Days = day;
            //var period = new SelectList(_lookUpRepository.GetPeriodName(), "Title", "Title").ToList();
            //ViewBag.Periods = period;
            var month = new SelectList(_lookUpRepository.GetMonthName(), "Title", "Title").ToList();
            ViewBag.Months = month;
        }

    }
}