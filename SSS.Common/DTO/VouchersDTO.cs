using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Common.DTO
{
    public class VouchersDTO
    {
        public int VoucherID { get; set; }
        public int Voucher_Type_ID { get; set; }
        public string Voucher_Date { get; set; }
        public string Voucher_No { get; set; }
        public string Reference { get; set; }
        public int OrganizationID { get; set; }
        public int BranchID { get; set; }
        public Nullable<int> EntryUserID { get; set; }
        public Nullable<System.DateTime> EntryDate { get; set; }
        public Nullable<int> ModifyUserID { get; set; }
        public Nullable<System.DateTime> ModifyDate { get; set; }
        public int DebitVoucherDetailID { get; set; }
        public int CreditVoucherDetailID { get; set; }
        public int AccountID { get; set; }
        public string TransType { get; set; }
        public decimal Amount { get; set; }
        public string Remarks { get; set; }
    }
}
