using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
   public class MySystemAlerts
    {
        public int AlertID { get; set; }
        public int SystemAlerts_OrganizationID { get; set; }
        public int SystemAlerts_BranchID { get; set; }
        public int CreatedByUserId { get; set; }
        public int SystemAlerts_GuardID { get; set; }
        public string AlertMessage { get; set; }
        public string AlertType { get; set; }
        public DateTime AlertDateTime { get; set; }
        public int Users_OrganizationID { get; set; }
        public int Users_BranchID { get; set; }
        public int Guards_Guards_ID { get; set; }
        public string GuardName { get; set; }
        public int GuardsType_GuardsType_ID { get; set; }
        public string GuardsType_TypeTitle { get; set; }
    }
}
