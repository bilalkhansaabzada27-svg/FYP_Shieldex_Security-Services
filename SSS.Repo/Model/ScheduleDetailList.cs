using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class ScheduleDetailList
    {
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public string Client { get; set; }
        public string LocationAddress { get; set; }
        public string ShiftName { get; set; }
        public TimeSpan ShiftStartTime { get; set; }
        public TimeSpan ShiftEndTime { get; set; }
        public string GuardCode { get; set; }
        public string GuardName { get; set; }
        public int OrganizationID { get; set; }
        public int BranchID { get; set; }
        public int ClientId { get; set; }
        public int ClientsLocationId { get; set; }
        public int ShiftId { get; set; }
    }
}



