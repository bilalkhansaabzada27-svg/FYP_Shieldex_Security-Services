using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
  public  class ApplyLeaveApi
    {
        public int guardId { get; set; }
        public string fromDate { get; set; }
        public string toDate { get; set; }
        public string reason { get; set; }
        public int createdBy { get; set; }
        public int leave_type_id { get; set; }


    }
}
