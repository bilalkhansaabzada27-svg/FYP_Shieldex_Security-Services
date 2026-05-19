using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Common.DTO
{
    public class ScheduleGuardDTO
    {
        public long Guard_Id { get; set; }
        public int GuardShiftsTypeId { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public int AssignmentTypeId { get; set; }
        public string GuardCode { get; set; }
        public string GuardName { get; set; }
        public string Phone { get; set; }
        public string Photo { get; set; }
        public string FatherName { get; set; }
    }
}
