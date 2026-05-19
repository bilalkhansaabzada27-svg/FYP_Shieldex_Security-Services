using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SSS.EF;

namespace SSS.Common
{
    public class DashboardContractedViewModel
    {
        public ContractedGuardsCount_Result conCount { get; set; }
      //  public List<ShiftContractDto> ShiftContractDto { get; set; }
        public string FromDate {get;set; }
        public string ToDate { get; set; }
    }
}
