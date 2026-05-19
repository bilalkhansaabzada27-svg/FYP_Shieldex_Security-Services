using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class VoucherDetails
    {
        public int VoucherDetailID { get; set; }
        public int VoucherID { get; set; }
        public int AccountID { get; set; }
        public decimal? Debit_Amount { get; set; }
        public decimal? Credit_Amount { get; set; }
        public string Cheque_No { get; set; }
        public DateTime? Cheque_Date { get; set; }
        public string Pay_Title { get; set; }
        public string BankBranch { get; set; }
        public int? ProjectID { get; set; }
        public int? ProcessID { get; set; }
        public string Remarks { get; set; }
        public int? BranchId { get; set; }
    }
}
