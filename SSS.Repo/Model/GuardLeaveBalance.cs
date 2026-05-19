using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class GuardLeaveBalance
    {
        public int LeaveBalance_ID { get; set; }
        public int Guard_ID { get; set; }
        public int CreatedBy_UserID { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public int AnnualLeaveBalance { get; set; }
        public int SickLeaveBalance { get; set; }
        public int FuneralLeaveBalance { get; set; }
    }
}
