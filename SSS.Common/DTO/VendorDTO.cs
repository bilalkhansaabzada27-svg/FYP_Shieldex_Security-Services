using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Common.DTO
{
    public class VendorDTO
    {
        public long Vendor_ID { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string VendorName { get; set; }
        public string Email { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string Phone { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public int Branch_ID { get; set; }
        public int Organization_ID { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string ContactPerson { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string CNIC { get; set; }
        public string VendorCode { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string Mobile { get; set; }
        public bool IsActive { get; set; }
        public long CreatedBy { get; set; }
        public int HeadAccountID { get; set; }
        public int AccountID { get; set; }
    }
}
