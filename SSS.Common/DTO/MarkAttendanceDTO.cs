using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Common.DTO
{
    public class MarkAttendanceDTO
    {
        public int AttendanceMasterID { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public DateTime AttendanceDate { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public int ShiftTypeId { get; set; }
        public string DisplayId { get; set; }
    }
}
