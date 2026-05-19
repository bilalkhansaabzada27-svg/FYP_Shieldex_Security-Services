using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class StockAssignment
    {
        public long StockAssign_ID { get; set; }
        public long AssignTo_ID { get; set; }
        public byte StockType_ID { get; set; }
        public long Item_ID { get; set; }
        public string ItemNo { get; set; }
        public DateTime AssignDate { get; set; }
        public decimal Quantity { get; set; }
        public decimal RemainingBalance { get; set; }
        public string Remarks { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int Organization_ID { get; set; }
        public int Branch_ID { get; set; }
        public string Size { get; set; }
        public DateTime AssignToDate { get; set; }
        public TimeSpan FromTime { get; set; }
        public TimeSpan ToTime { get; set; }
    }
}
