using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class ClientScheduledMasterAndDetailList
    {
        public long ScheduleMasterId { get; set; }
        public long ClientId { get; set; }
        public string ClientTitle { get; set; }
        public string ClientCode { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public string Remarks { get; set; }
        public DateTime CreatedDate { get; set; }
        public int DayScheduleGuards { get; set; }
        public int NightScheduleGuards { get; set; }
        public int BothScheduleGuards { get; set; }
        public int DayContractGuards { get; set; }
        public int NightContractGuards { get; set; }
    }
}
