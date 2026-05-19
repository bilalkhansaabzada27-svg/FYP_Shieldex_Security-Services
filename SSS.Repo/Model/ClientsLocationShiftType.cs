using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class ClientsLocationShiftType
    {
        public byte ClientsLocationShiftType_ID { get; set; }
        public long Clients_ID { get; set; }
        public long ClientsLocationId { get; set; } // ClientsLocationId
        public string Title { get; set; }
        public TimeSpan? ShiftStartTime { get; set; }
        public TimeSpan? ShiftEndTime { get; set; }
       
    }
}
