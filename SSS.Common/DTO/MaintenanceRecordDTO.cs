using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace SSS.Common.DTO
{
    public class MaintenanceRecordDTO
    {
        public long MaintenanceRecord_ID { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public Nullable<long> Item_ID { get; set; }
        public Nullable<int> Branch_ID { get; set; }
        public Nullable<int> Organization_ID { get; set; }
        public Nullable<long> UsersProfile_ID { get; set; }
        public string ItemNumber { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string ServiceDate { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string NextDueDate { get; set; }
        public System.DateTime CreatedDate { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string Description { get; set; }
        public string RepairedBy { get; set; }
        public string SupervisorName { get; set; }
        public HttpPostedFileBase BillCopyPosted { get; set; }
        public string BillCopy { get; set; }
    }
}
