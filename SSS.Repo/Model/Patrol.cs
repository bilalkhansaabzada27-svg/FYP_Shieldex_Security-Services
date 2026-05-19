using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class Patrol
    {
        public int PatrolID { get; set; }
        public int GuardID { get; set; }
        public int ClientId { get; set; }
        public string GuardIdShiftIdClientId { get; set; }        
        public string Location { get; set; }
        public TimeSpan PatrolStartTime { get; set; }
        public TimeSpan PatrolEndTime { get; set; } 
        public string PatrolStatus { get; set; }
        public string Remarks { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }      
        public string DisplayId { get; set; }
        public string DispalyTitle { get; set; }
        public int OrganizationId { get; set; }
        public int BranchId { get; set; }
        public int ClientLocationId { get; set; }
        public int ClientLocationShiftTypeId { get; set; }
    }
}
