using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace SSS.Common.DTO
{
    public class ClientFeedbackDTO
    {
        public long ClientsFeedback_ID { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public long Clients_ID { get; set; }
        public long UsersProfile_ID { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string FeedbackDate { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string UniformRating { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string GunCondition { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string Punctuality { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string GuardsPerformance { get; set; }
        public string ClientRemarks { get; set; }
        public string RemarksbySupervisor { get; set; }
        public string ScannedForm { get; set; }
        public HttpPostedFileBase ScannedFormPosted { get; set; }
        public Nullable<bool> IsDeleted { get; set; }
        public int Organization_ID { get; set; }
        public int Branch_ID { get; set; }
        public int Guards_ID { get; set; }


    }
}
