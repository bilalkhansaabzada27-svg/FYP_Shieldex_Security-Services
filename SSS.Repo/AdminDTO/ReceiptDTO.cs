using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.AdminDTO
{
    public class ReceiptDTO
    {
        public int ReceiptID { get; set; }
        public string FeeReceiptNo { get; set; }
        [Required(ErrorMessage = "This field cannot be blank.")]
        public System.DateTime ReceiptDate { get; set; }
        public Nullable<int> OrganizationID { get; set; }
        public Nullable<int> BranchID { get; set; }
        public Nullable<int> EntryUserID { get; set; }
        public Nullable<System.DateTime> EntryDate { get; set; }
        public Nullable<System.DateTime> ModifyDate { get; set; }
        public Nullable<int> ModifyUserID { get; set; }
        public Nullable<int> AccountId { get; set; }
        [Required(ErrorMessage = "This field cannot be blank.")]
        public Nullable<int> ClientId { get; set; }

        [Required(ErrorMessage = "This field cannot be blank.")]
        public Nullable<float> ReceiptAmount { get; set; }
        public string Remarks { get; set; }

    }
}
