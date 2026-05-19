using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class ClientLeaveList
    {
        public long GuardsLeave_ID { get; set; }
        public long Guards_ID { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string ReasonOfLeave { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int Organization_ID { get; set; }
        public int Branch_ID { get; set; }
        public byte ShiftType_ID { get; set; }
        public long? ClinetID { get; set; }
        public int? LeaveType_ID { get; set; }
        public long Clients_ID { get; set; }
        public long UsersProfile_ID { get; set; }
        
    }
}
