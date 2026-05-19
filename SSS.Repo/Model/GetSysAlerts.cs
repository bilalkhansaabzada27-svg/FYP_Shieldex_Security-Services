using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class GetSysAlerts
    {
        public int GuardID { get; set; }
        public int Clients_ID { get; set; }
        public int GuardsType_ID { get; set; }
        public string AlertMessage { get; set; }
        public string GuardName { get; set; }
        public string TypeTitle { get; set; }
        public string Title { get; set; }
    }
}
