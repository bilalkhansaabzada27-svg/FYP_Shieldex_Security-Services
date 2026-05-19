using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class StockAssignmentList
    {
        public string ItemNo { get; set; }
        public string ItemName { get; set; }
        public long StockAssign_ID { get; set; }
        public Nullable<decimal> RemainingBalance { get; set; }
        public System.DateTime AssignDate { get; set; }
        public decimal Quantity { get; set; }
        public string Remarks { get; set; }
        public string GuardName { get; set; }
        public string GuardCode { get; set; }
        public string StockTypeTitle { get; set; }
        public decimal Stock_ID { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal Unit { get; set; }
    }
}
