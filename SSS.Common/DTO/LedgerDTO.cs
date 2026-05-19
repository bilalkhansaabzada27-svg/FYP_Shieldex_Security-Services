using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Common.DTO
{
  public  class LedgerDTO
    {
        [Required(ErrorMessage = "This field is required.")]
        public string FromDate { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string ToDate { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public int ParentAccount { get; set; }
        public Nullable<int> ChildAccount { get; set; }
    }
}
