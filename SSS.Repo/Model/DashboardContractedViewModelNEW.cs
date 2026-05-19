using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class DashboardContractedViewModelNEW
    { // SSS.Repo.Model.DashboardContractedViewModelNEW

        public List<ClientShiftWithLocation> ClientShiftWithLocation { get; set; }
        public List<GuardsOnDutyDto> GuardsOnDutyDtoList { get; set; }


        public GuardsOnDutyDto GuardsOnDutyDto { get; set; }
        public List<ShiftContractDto> ShiftContractDto { get; set; }
        public string FromDate { get; set; }
        public DateTime SelectedDate { get; set; }
        public string SelectedDateString { get; set; }

        public string ToDate { get; set; }
    }
}
