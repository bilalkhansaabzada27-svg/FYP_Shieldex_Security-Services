using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
  public class SP_funeral_leave
    {
       
            public int GuardsLeaveId { get; set; }
            public int GuardsId { get; set; }
            public DateTime FromDate { get; set; }
            public DateTime ToDate { get; set; }
            public string Client { get; set; }
            public string ReasonOfLeave { get; set; }
            public string ShiftType { get; set; }
            public string GuardName { get; set; }
            public string Phone { get; set; }
            public string LocationName { get; set; }
            public string Address { get; set; }
            public string GuardCode { get; set; }
            public DateTime CreatedDate { get; set; }
            public int UsersProfileId { get; set; }
            public int ShiftTypeId { get; set; }
        
            public string GuardSignature { get; set; }
            public TimeSpan ShiftStartTime { get; set; }
            public TimeSpan ShiftEndTime { get; set; }

    }
}
