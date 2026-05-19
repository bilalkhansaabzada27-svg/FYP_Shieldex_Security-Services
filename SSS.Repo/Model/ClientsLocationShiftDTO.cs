using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class ClientsLocationShiftDTO
    {
        public byte ClientsLocationShiftType_ID { get; set; }
        public long Clients_ID { get; set; }
        public long ClientsLocationId { get; set; }
        public string ShiftTitle { get; set; }
        public TimeSpan? ShiftStartTime { get; set; }
        public TimeSpan? ShiftEndTime { get; set; }
        public string LocationName { get; set; }
        public string ClientName { get; set; }
    }
}
