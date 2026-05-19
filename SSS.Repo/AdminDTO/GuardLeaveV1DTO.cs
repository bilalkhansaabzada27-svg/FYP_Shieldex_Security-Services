using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.AdminDTO
{
    public class GuardLeaveV1DTO
    {
        public long GuardsLeave_ID { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public long Guards_ID { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string FromDate { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string ToDate { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string ReasonOfLeave { get; set; }
        public long UsersProfile_ID { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int Organization_ID { get; set; }
        public int Branch_ID { get; set; }
        public int AnnualLeaveBalance { get; set; }
        public int SickLeaveBalance { get; set; }
        public int FuneralLeaveBalance { get; set; }
        public int LeaveBalance_ID { get; set; }
        public int GuardsType_ID { get; set; }
        public int GuardsStatus_ID { get; set; }
        //public int ShiftType_ID { get; set; }
        public string ShiftType { get; set; }
        public string Shift { get; set; }
        public long ClinetID { get; set; }
        public string Client { get; set; }
        public string GuardCode { get; set; }
        public string GuardName { get; set; }
        public string LeaveType { get; set; }
        public int leave_type_id { get; set; }
        public string leave_type_name { get; set; }
        public string DisplayId { get; set; }
        public int LeaveStatusId { get; set; }
        public String Remarks { get; set; }
        public int ClientLocation_ID { get; set; }
        public int ClientLocation_ShfitId { get; set; }
        public int WorkingDays { get; set; }
        public string GuardSignature { get; set; }
    }
}
