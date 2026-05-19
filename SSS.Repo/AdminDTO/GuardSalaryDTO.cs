using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.AdminDTO
{
    public class SalaryHeadDto
    {
        public int SalaryHeadId { get; set; }
        public string SalaryMonth { get; set; }
        public int SalaryYear { get; set; }
        public DateTime CreatedDate { get; set; }
        public long CreatedBy { get; set; }
        public int OrganizationId { get; set; }
        public int BranchId { get; set; }
        public DateTime? SalaryDateFrom { get; set; }
        public DateTime? SalaryDateTo { get; set; }
    }

    public partial class GuardsPayInfo
    {
        public long GuardID { get; set; }
        public string GuardCode { get; set; }
        public string GuardName { get; set; }
        public string FatherName { get; set; }
        public byte GuardsTypeID { get; set; }
        public string TypeTitle { get; set; }
        public string District { get; set; }
        public string Tehsil { get; set; }
        public string CurrentAddress { get; set; }
        public string PermanentAddress { get; set; }
        public string Religion { get; set; }
        public string NameOfWitness { get; set; }
        public string WitnessCNIC { get; set; }
        public string WitnessContactNo { get; set; }
        public string SupervisorName { get; set; }
        public byte GuardsStatusID { get; set; }
        public string StatusTitle { get; set; }
        public string Gender { get; set; }
        public string IdCardNumber { get; set; }
        public Nullable<System.DateTime> DateOfBirth { get; set; }
        public decimal Pay { get; set; }
        public string Phone { get; set; }
        public Nullable<System.DateTime> JoiningDate { get; set; }
        public string Photo { get; set; }
        public Nullable<System.DateTime> ExitDate { get; set; }
        public string LambardarVerification { get; set; }
        public string SupervisorReport { get; set; }
        public string PoliceStationVerification { get; set; }
        public Nullable<decimal> EubiRate { get; set; }
        public Nullable<decimal> PessiRate { get; set; }
        public string PostOffice { get; set; }
        public string PoliceStation { get; set; }
        public string SalaryType { get; set; }
    }

    public partial class SalaryListDatewise
    {
        public int SalaryHead_ID { get; set; }
        public int SalaryYear { get; set; }
        public string SalaryMonth { get; set; }
        public Nullable<decimal> TotalAmount { get; set; }
        public Nullable<System.DateTime> DateGenerated { get; set; }
        public DateTime SalaryDateFrom { get; set; }
        public DateTime SalaryDateTo { get; set; }
    }

    public partial class SalaryPrintDatewise
    {
        public Nullable<long> SalaryDetail_ID { get; set; }
        public string IdCardNumber { get; set; }
        public int SalaryHead_ID { get; set; }
        public string SalaryMonth { get; set; }
        public int SalaryYear { get; set; }
        public long CreatedBy { get; set; }
        public string Phone { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public Nullable<long> Guard_ID { get; set; }
        public string GuardCode { get; set; }
        public string GuardName { get; set; }
        public Nullable<decimal> GuardPay { get; set; }
        public Nullable<decimal> NetTotal { get; set; }
        public Nullable<decimal> NoOfOvertimeHours { get; set; }
        public Nullable<int> NoOfShifts { get; set; }
        public Nullable<decimal> DailyCash { get; set; }
        public Nullable<int> DailyCashShift { get; set; }
        public Nullable<decimal> DailyRate { get; set; }
        public Nullable<int> DailyRateShift { get; set; }
        public Nullable<decimal> RatePerHour { get; set; }
        public Nullable<decimal> RatePerShift { get; set; }
        public Nullable<int> ReplacementShift { get; set; }
        public Nullable<decimal> ReplacementCash { get; set; }
        public Nullable<int> CashReplacementShift { get; set; }
        public Nullable<decimal> CashReplacementCash { get; set; }
        public Nullable<int> OverTimeHrs { get; set; }
        public Nullable<decimal> OverTimeCash { get; set; }
        public Nullable<int> CashOTHours { get; set; }
        public Nullable<decimal> CashOT { get; set; }
        public DateTime SalaryDateFrom { get; set; }
        public DateTime SalaryDateTo { get; set; }
        public string GuardAddress { get; set; }
        public string SocialSecurityNumber { get; set; }
    }

}
