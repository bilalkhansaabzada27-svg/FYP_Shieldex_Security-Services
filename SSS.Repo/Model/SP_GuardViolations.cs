using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
   public class SP_GuardViolations
    {
        public string Id { get; set; } 
        public string Title { get; set; } 
        public int BranchID { get; set; } 
        public int OrganizationID { get; set; } 
        public int ScheduleMasterId { get; set; } 
        public string CreatedBy { get; set; } //
    }
}
