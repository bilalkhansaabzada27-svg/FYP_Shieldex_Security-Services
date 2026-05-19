using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace SSS.Common.DTO
{
    public class StockDTO
    {
        public long Stock_ID { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public int Item_ID { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public long Vendor_ID { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public decimal ActualQuantity { get; set; }
        public Nullable<decimal> RemainingBalance { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public byte StockType_ID { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string StockDate { get; set; }
        public string Remarks { get; set; }
        public long CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public int Organization_ID { get; set; }
        public int Branch_ID { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public decimal Unit { get; set; }
        public decimal TotalPrice { get; set; }
        public string BillCopy { get; set; }
        public HttpPostedFileBase BillCopyPosted { get; set; }
    }
}
