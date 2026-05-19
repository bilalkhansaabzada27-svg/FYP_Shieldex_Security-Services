using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class SP_GetScheduleDatesByClientId
    {
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public long ScheduleMasterId { get; set; }
        public long ClientId { get; set; }
    }
}
