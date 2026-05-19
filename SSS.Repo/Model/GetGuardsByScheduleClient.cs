using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class GetGuardsByScheduleClient
    {
        public int GuardId { get; set; }
        public int ClientId { get; set; }
        public int BranchId { get; set; }
        public int OrganizationID { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public int ShiftsTypeId { get; set; }
        public string ScheduleRemarks { get; set; }
    }
}
