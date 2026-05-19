using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.AdminDTO
{
    public class GuardsLeaveBalanceDTO
    {
        public int AvailedFuneralLeaves { get; set; }
        public int AvailedSickLeaves { get; set; }
        public int AvailedAnnualLeaves { get; set; }
        public int FuneralLeaveBalance { get; set; }
        public int SickLeaveBalance { get; set; }
        public int AnnualLeaveBalance { get; set; }
        public string GuardCode { get; set; }
        public string GuardName { get; set; }
        public long LeaveBalance_ID { get; set; }
        public long Guards_ID { get; set; }
    }

    public class GuardLeaveBalanceDTO
    {
        public int LeaveBalance_ID { get; set; }
        public long Guard_ID { get; set; }
        public long CreatedBy_UserID { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public int AnnualLeaveBalance { get; set; }
        public int SickLeaveBalance { get; set; }
        public int FuneralLeaveBalance { get; set; }
    }

    public class LeaveTypeDTO
    {
        public int leave_type_id { get; set; }
        public string leave_type_name { get; set; }
    }

    public class GuardDropDTO
    {
        public long Guards_ID { get; set; }
        public string GuardName { get; set; }
    }

}
