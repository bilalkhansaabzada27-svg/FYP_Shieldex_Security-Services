using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class GuardScheduleDetailGuardLeave
    {
        public long GuardId { get; set; }
        public int ShiftTypeId { get; set; }
        public long ScheduleDetailId { get; set; }
        public long ScheduleMasterId { get; set; }
        public long ClientId { get; set; }
        public string Client { get; set; }
        public string Shifts { get; set; }
    }
}
