using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class AttendanceReport
    {
        public int ShiftType_ID { get; set; }
        public DateTime AttendanceDate { get; set; }
        public long Guards_ID { get; set; }
        public string GuardName { get; set; }
        public string GuardCode { get; set; }
        public Decimal Pay { get; set; }
        public string ShiftType { get; set; }
        public string AttendanceStatus { get; set; }
        public long Clients_ID { get; set; }
        public string Client { get; set; }
        public string ShiftWithClient { get; set; }

        public Nullable<int> Presents { get; set; }
        public Nullable<int> Absents { get; set; }
    }
}
