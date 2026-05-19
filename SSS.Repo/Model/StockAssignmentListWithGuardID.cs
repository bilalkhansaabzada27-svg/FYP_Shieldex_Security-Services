using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
   public class StockAssignmentListWithGuardID
    {
        public int ItemNo { get; set; }
        public string ItemName { get; set; }
        public int StockAssign_ID { get; set; }
        public decimal RemainingBalance { get; set; }
        public DateTime AssignDate { get; set; }
        public int Quantity { get; set; }
        public string Remarks { get; set; }
        public int Guards_ID { get; set; }
        public string GuardName { get; set; }
        public string GuardCode { get; set; }
        public string StockTypeTitle { get; set; }
    }
}
