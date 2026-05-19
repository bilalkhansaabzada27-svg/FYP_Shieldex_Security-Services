using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Common.DTO
{
    public class FiringRecordDTO
    {
        
        public long FiringRecord_ID { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public long Guards_ID { get; set; }
        public int Branch_ID { get; set; }
        public int Organization_ID { get; set; }
        public long UsersProfile_ID { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public long Item_ID { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string FiringDate { get; set; }
        public System.DateTime CreatedDate { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public int ShotsFired { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string Remarks { get; set; }
        public string ItemNumber { get; set; }
        public string SupervisorName { get; set; }

    }
}
