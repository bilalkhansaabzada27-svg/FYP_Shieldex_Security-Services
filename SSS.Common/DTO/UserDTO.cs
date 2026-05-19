using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace SSS.Common.DTO
{
    public class UserDTO
    {

        public bool NotifyViaEmail { get; set; }

        public long UsersProfile_ID { get; set; }
        public byte UsersProfileType_ID { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public byte UsersProfileStatus_ID { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string UserName { get; set; }
        public string FatherName { get; set; }
        public string ProfileCode { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string Email { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string Password { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string Address { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string City { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string MobileNumber { get; set; }
        public string Phone { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string Gender { get; set; }
        public Nullable<System.DateTime> DateOfBirth { get; set; }
        public string ProfilePhoto { get; set; }
        public HttpPostedFileBase ProfilePhotoPosted { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public long CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<long> ModifiedBy { get; set; }
        public string Note { get; set; }
        public Nullable<bool> IsDeleted { get; set; }
        public Nullable<int> Organization_ID { get; set; }
        public Nullable<int> Branch_ID { get; set; }
        public Nullable<int> DepartmentId { get; set; }

    }
}
