using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model.Billing
{
    public class BillingHead
    {
        public long BillingHead_ID { get; set; } // news
        public string BillingMonth { get; set; }
        public int BillingYear { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public long CreatedBy { get; set; }
        public int Organization_ID { get; set; }
        public int Branch_ID { get; set; }
        public DateTime BillFromDate { get; set; }
        public DateTime BillToDate { get; set; }
    }

}
