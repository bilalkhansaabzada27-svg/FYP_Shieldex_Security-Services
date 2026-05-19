using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class GuardsLeaveWithDetails
    {
        public long GuardsLeave_ID { get; set; }
        public long Guards_ID { get; set; }
        public string GuardName { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int ShiftType_ID { get; set; }
        public string Title { get; set; }
        public string ReasonOfLeave { get; set; }
        public string Remarks { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public int leave_type_id { get; set; }
        public int LeaveStatusId { get; set; }
    }
}
