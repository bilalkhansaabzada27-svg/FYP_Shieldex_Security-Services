using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class SP_EmployeeViolations
    {
        public int Clients_ID { get; set; }
        public string ClientNameWithShift { get; set; }
        public int ScheduleMasterId { get; set; }
        public DateTime CreatedDate { get; set; }
        public int BranchID { get; set; }
        public int OrganizationID { get; set; }
        public DateTime DateFrom { get; set; }
    }
}
