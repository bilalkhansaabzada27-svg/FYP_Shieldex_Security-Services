using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class PaymentReceipt
    {
        [Key]
        public int ReceiptID { get; set; }

       
        public string ReceiptNo { get; set; }

        
        public DateTime ReceiptDate { get; set; }

      
        public int? ClientAccountID { get; set; }

      
        public int? ClientID { get; set; }

      
        public double? ReceiptAmount { get; set; }

       
        public string TransactionType { get; set; }

      
        public string Cheque_No { get; set; }

        
        public DateTime? Cheque_Date { get; set; }

   
        public string Remarks { get; set; }

    
        public int? DepositAccountID { get; set; }

        
        public int? VoucherID { get; set; }

       
        public int? ParialFeeVoucherID { get; set; }

       
        public int? Ref_VoucherID { get; set; }

       
        public int? OrganizationID { get; set; }

        
        public int? BranchID { get; set; }

      
        public int? EntryUserID { get; set; }

        
        public DateTime? EntryDate { get; set; }

    
        public int? ModifyUserID { get; set; }

      
        public DateTime? ModifyDate { get; set; }

      
        public string Refrence { get; set; }

        
        public decimal? Discountamount { get; set; }

       
        public DateTime? VucherOfPrevious { get; set; }
    }
}
