using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class AttendanceMasterAndDetailList
    {
        public long AttendanceMaster_ID { get; set; }
        public DateTime AttendanceDate { get; set; }
        public string Title { get; set; }
        public byte ShiftType_ID { get; set; }
        public int ScheduledGuard { get; set; }
        public int Present { get; set; }
        public int Replacement { get; set; }
        public int Absents { get; set; }
        public int Leave { get; set; }
        public int NoOfCashPerson { get; set; }
        public int NoOfOTPerson { get; set; }
        public TimeSpan ShiftStartTime { get; set; }
        public TimeSpan ShiftEndTime { get; set; }
    }
}
