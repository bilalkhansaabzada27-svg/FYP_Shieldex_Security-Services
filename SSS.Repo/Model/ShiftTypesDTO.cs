using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
   public class ShiftTypesDTO
    {
        public string ShiftNameWithTiming { get; set; }
        public byte ShiftType_ID { get; set; }
        public string Title { get; set; }
        public DateTime? ShiftTimeFrom { get; set; }
        public DateTime? ShiftTimeTo { get; set; }
        public TimeSpan? ShiftStartTime { get; set; }
        public TimeSpan? ShiftEndTime { get; set; }
    }
}
