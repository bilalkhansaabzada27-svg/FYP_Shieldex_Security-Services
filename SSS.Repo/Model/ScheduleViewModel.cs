using SSS.Common.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class ScheduleViewModel
    {
        public ScheduleDTO guardDTO { get; set; }
        public List<FindAvailableGuards> guardModel { get; set; }
        public int AssignmentID { get; set; }
        public int ShiftID { get; set; }
    }
}
