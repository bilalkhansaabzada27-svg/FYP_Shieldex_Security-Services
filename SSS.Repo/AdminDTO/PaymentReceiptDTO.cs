using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.AdminDTO
{
    public class PaymentReceiptDTO
    {
        public decimal ReceiptAmount { get; set; }
        public int BranchID { get; set; }
        public int OrganizationID { get; set; }
        public string Remarks { get; set; }
        public DateTime ReceiptDate { get; set; }
        public int ReceiptID { get; set; }
        public string ReceiptNo { get; set; }
        public string ClientName { get; set; }
        public string UserName { get; set; }
    }
}
