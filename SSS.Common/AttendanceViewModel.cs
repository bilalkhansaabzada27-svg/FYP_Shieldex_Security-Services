using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SSS.Common.DTO;
using SSS.EF;

namespace SSS.Common
{
    public class AttendanceViewModel
    {
        public MarkAttendanceDTO markDTO { get; set; }
        public List<GuardsListForAttendance_Result> guardModel { get; set; }
    }
}
