using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.AdminDTO
{
    public class ScheduleDetailGuardAndClient
    {
        public long ScheduleDetailId { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public string GuardShift { get; set; }
        public string ClientCode { get; set; }
        public string Client { get; set; }
        public string GuardCode { get; set; }
        public string GuardName { get; set; }
        public int ContractedDay { get; set; }
        public int ContractedNight { get; set; }
        public int ScheduleDay { get; set; }
        public int ScheduleCount { get; set; }
        public TimeSpan ShiftStartTime { get; set; }
        public TimeSpan ShiftEndTime { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
    }
}
