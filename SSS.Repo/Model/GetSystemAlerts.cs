using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
   public class GetSystemAlerts
    {
        public int AlertID { get; set; }
        public long Clients_ID { get; set; }
        public int OrganizationID { get; set; }
        public int BranchID { get; set; }
        public int CreatedByUserId { get; set; }
        public int GuardID { get; set; }
        public int GuardsType_ID { get; set; }
        public string AlertMessage { get; set; }
        public string CreatedByUserName { get; set; }

        public string AlertType { get; set; }
        public DateTime AlertDateTime { get; set; }
        public string Guard_Type { get; set; }

    }
}
