using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Common.DTO
{
    public class StockReportDTO
    {
        [Required(ErrorMessage = "This field is required.")]
        public string FromDate { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string ToDate { get; set; }
        public Nullable<int> VendorID { get; set; }
        public Nullable<int> ItemID { get; set; }
        public Nullable<int> StockTypeID { get; set; }
        public Nullable<int> FromLocation { get; set; }
        public Nullable<int> ToLocation { get; set; }
        public bool IsAssign { get; set; }

    }
}
