using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class GuardsLeave
    {
        public long GuardsLeave_ID { get; set; }
        public long Guards_ID { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string ReasonOfLeave { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int Organization_ID { get; set; }
        public int Branch_ID { get; set; }
        public long? ClinetID { get; set; }
        public int ClientLocation_ID { get; set; }
        public int ClientLocation_ShfitId { get; set; }
        public int? leave_type_id { get; set; }
        public int LeaveStatusId { get; set; }
        public string Remarks { get; set; }
        public int WorkingDays { get; set; }
        public string GuardSignature { get; set; }
    }
}
