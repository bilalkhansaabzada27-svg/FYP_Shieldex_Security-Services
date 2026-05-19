using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class GuardsScheduleWithCLients
    {
        public long Guards_ID { get; set; }
        public long Clients_ID { get; set; }
        public string Title { get; set; }
        public string DisplayId { get; set; }
        public string TypeTitle { get; set; }
        public string GuardName { get; set; }
        public int GuardsType_ID { get; set; }
        public long UsersProfile_ID { get; set; }
        public string DisplayTitle { get; set; }
        public long ShiftID { get; set; }
        public long ClientsLocationShiftType_ID { get; set; }
    }
}
