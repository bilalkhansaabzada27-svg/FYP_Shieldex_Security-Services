using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace SSS.Common.DTO
{
    public class StockAssignmentDTO
    {
        public long StockAssign_ID { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public long AssignTo_ID { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public byte StockType_ID { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public long Item_ID { get; set; }
        public string ItemNo { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string AssignDate { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public decimal Quantity { get; set; }
        public string Remarks { get; set; }
        public long CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public int Organization_ID { get; set; }
        public int Branch_ID { get; set; }
        public Nullable<decimal> RemainingBalance { get; set; }
        public DateTime AssignToDate { get; set; }
        public DateTime FromTime { get; set; }
        public DateTime ToTime { get; set; }
    }
}
