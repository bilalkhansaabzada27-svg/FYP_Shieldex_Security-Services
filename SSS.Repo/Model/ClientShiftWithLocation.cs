using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class ClientShiftWithLocation
    {
        public int ClientID { get; set; }
        public string ClientName { get; set; }
        public string Address { get; set; }
        public string ShiftName { get; set; }
        public int ScheduleMasterId { get; set; }
        public DateTime CreatedDate { get; set; }
        public int BranchID { get; set; }
        public int OrganizationID { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public int GuardCount { get; set; }
    }
}
