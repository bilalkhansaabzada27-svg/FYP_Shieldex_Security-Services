using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
   public class SupervisorRouteSheetReport
    {
        public int AttendanceMaster_ID { get; set; }
        public int UsersProfile_ID { get; set; }
        public int ShiftType_ID { get; set; }
        public DateTime AttendanceDate { get; set; }
        public int Branch_ID { get; set; }
        public int Organization_ID { get; set; }
        public DateTime CreatedDate { get; set; }
        public int AttendanceDetail_ID { get; set; }
        public int AttendanceStatus_ID { get; set; }
        public int AssignmentType_ID { get; set; }
        public int Guards_ID { get; set; }
        //public int Clients_ID { get; set; }
        public int DetailRemarks { get; set; }
        public DateTime CheckInTime { get; set; }
        public DateTime CheckOutTime { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public string LoactionName { get; set; }
        public string LocationAddress { get; set; }
        public string GuardName { get; set; }
    }
}
