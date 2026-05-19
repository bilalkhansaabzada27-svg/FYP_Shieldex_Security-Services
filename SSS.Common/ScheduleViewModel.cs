using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SSS.Common.DTO;
using SSS.EF;

namespace SSS.Common
{
    public class ScheduleViewModel
    {
        public ScheduleDTO guardDTO { get; set; }
        public List<FindAvailableGuards_Result> guardModel { get; set; }
        public int AssignmentID { get; set; }
        public int ShiftID { get; set; }
    }
}
