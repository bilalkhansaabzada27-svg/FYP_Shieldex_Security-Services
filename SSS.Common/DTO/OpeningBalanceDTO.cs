using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Common.DTO
{
    public class OpeningBalanceDTO
    {
        public int VoucherID { get; set; }
        public int VoucherDetailID { get; set; }

        [Required(ErrorMessage = "This field is required.")]
        public int AccountID { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public int Voucher_Type_ID { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string Voucher_Date { get; set; }
        public string Voucher_No { get; set; }
        public decimal Credit_Amount { get; set; }
        public decimal Debit_Amount { get; set; }
        public string  Remarks { get; set; }
        public int OrganizationID { get; set; }
        public int BranchID { get; set; }
        public int EntryUserID { get; set; }
        public DateTime EntryDate { get; set; }
        public int ModifyUserID { get; set; }
        public DateTime ModifyDate { get; set; }
        public bool IsOpening { get; set; }
    }
}
