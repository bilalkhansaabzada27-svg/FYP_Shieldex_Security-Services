using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class FieldSupervisorAttendance
    {
        public long AttendanceMaster_ID { get; set; }
        public DateTime AttendanceDate { get; set; }
        public string Shiftname { get; set; }
        public byte ShiftType_ID { get; set; }
        public int ScheduledGuard { get; set; }
        public int Present { get; set; }
        public int Replacement { get; set; }
        public int Absents { get; set; }
        public int Leave { get; set; }
        public int NoOfCashPerson { get; set; }
        public int NoOfOTPerson { get; set; }
        public string ClientName { get; set; }
        public TimeSpan ShiftStartTime { get; set; }
        public TimeSpan ShiftEndTime { get; set; }
        public DateTime CheckInTime { get; set; }
        public DateTime CheckOutTime { get; set; }
        public string ClientLocation { get; set; }

       

    }
}
