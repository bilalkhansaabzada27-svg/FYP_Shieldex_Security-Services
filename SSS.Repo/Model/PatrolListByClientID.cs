using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class PatrolListByClientID
    {
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public string Address { get; set; }
        public int PatrolID { get; set; }
        public int GuardID { get; set; }
        public string Location { get; set; }
        public TimeSpan PatrolStartTime { get; set; }
        public TimeSpan PatrolEndTime { get; set; }
        public string PatrolStatus { get; set; }
        public string Remarks { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string GuardName { get; set; }
        public int BranchId { get; set; }
        public int OrganizationId { get; set; }
    }
}
