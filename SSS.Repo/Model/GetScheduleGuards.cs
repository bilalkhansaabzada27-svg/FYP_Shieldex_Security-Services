using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class GetScheduleGuards
    {
        public long ScheduleMasterId { get; set; }
        public long ScheduleDetailId { get; set; }
        public int OrganizationID { get; set; }
        public int BranchID { get; set; }
        public long ClientID { get; set; }
        public int ClientsLocationId { get; set; }
        public long Guards_ID { get; set; }       
     
    }
}
