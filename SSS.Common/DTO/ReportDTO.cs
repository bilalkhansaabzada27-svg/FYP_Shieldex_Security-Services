using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Common.DTO
{
    public class ReportDTO
    {
        [Required(ErrorMessage = "This field is required.")]
        public string FromDate { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string ToDate { get; set; }
        public int ShiftTypeId { get; set; }
        public string DisplayId { get; set; }
    }
}
