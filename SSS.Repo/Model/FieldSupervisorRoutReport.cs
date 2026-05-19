using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
  public  class FieldSupervisorRoutReport
    {
        public int ShiftType_ID { get; set; }
        public int Guards_ID { get; set; }
        public DateTime dateTo { get; set; }
        public DateTime dateFrom { get; set; }
        public int Branch_ID { get; set; }
        public int Organization_ID { get; set; }
    }
}
