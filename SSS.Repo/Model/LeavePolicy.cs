using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class LeavePolicy
    {
        public int LeavePolicyId { get; set; }
        public int OrganizationId { get; set; }
        public string Name { get; set; }
        public int SickLeave { get; set; }
        public int AnnualLeave { get; set; }
        public int FuneralLeave { get; set; }
    }
}
