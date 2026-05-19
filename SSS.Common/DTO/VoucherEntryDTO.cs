using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Common.DTO
{
    public class VoucherEntryDTO
    {
        public int ID { get; set; }
        public int AccountID { get; set; }
        public string AccountName { get; set; }
        public string TransType { get; set; }
        public decimal Amount { get; set; }
        public string Remarks { get; set; }
    }
}
