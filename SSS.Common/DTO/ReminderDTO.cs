using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace SSS.Common.DTO
{
    public class ReminderDTO
    {
        public long ReminderId { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string EventName { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string EventDetail { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string StartDate { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string EndDate { get; set; }
        public int ProfileId { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public int ReminderStatusID { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public bool IsDeleted { get; set; }
        public decimal Amount { get; set; }
        public string ScannedCopy { get; set; }
        public HttpPostedFileBase ScannedCopyPosted { get; set; }

    }
}
