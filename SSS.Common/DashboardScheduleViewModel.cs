using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SSS.EF;

namespace SSS.Common
{
    public class DashboardScheduleViewModel
    {
        public ScheduleGuardsCount_Result schCount { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }

    }
}
