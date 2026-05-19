using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
  public class SupervisorRouteSheet
    {
        public int ShiftType_ID { get; set; }
        public int AssignmentType_ID { get; set; }
        public DateTime AttendanceDate { get; set; }
        public int Guards_ID { get; set; }
        public string GuardName { get; set; }
        public string GuardCode { get; set; }
        public string Pay { get; set; }
        public string ShiftType { get; set; }
        public string AttendanceStatus { get; set; }
        public int Clients_ID { get; set; }
        public string Client { get; set; }
        public string ShiftWithClient { get; set; }
        public int Presents { get; set; }
        public int Absents { get; set; }
        public int assignmentType { get; set; }
        public DateTime dateTo { get; set; }
        public DateTime dateFrom { get; set; }
    }
}
