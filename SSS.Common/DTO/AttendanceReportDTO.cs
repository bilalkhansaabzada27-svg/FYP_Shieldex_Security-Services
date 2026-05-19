using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Common.DTO
{
  public  class AttendanceReportDTO
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int ShiftiTypeID { get; set; }
        public int AssignmentTypeID { get; set; }
        public string DisplayId { get; set; }
    }
}
