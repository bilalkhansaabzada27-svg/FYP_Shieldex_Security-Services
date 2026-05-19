using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Common.DTO
{
    public class GenerateDTO
    {
        public DateTime BillFromDate { get; set; }
        public DateTime BillToDate { get; set; }

        public string Day { get; set; }
        public string Period { get; set; }

        [Required(ErrorMessage = "This field is required.")]
        public string Month { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public int Year { get; set; }

        [Required(ErrorMessage = "This field is required.")]
        public DateTime SalaryDate { get; set; }

        [Required(ErrorMessage = "This field is required.")]
        public DateTime SalaryFromDate { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public DateTime SalaryToDate { get; set; }
    }
}
