using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class UsersProfileV1
    {
        public long UsersProfile_ID { get; set; }
        public byte UsersProfileType_ID { get; set; }
        public byte UsersProfileStatus_ID { get; set; }
        public string UserName { get; set; }
        public string FatherName { get; set; }
        public string ProfileCode { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Gender { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Phone { get; set; }
        public string MobileNumber { get; set; }
        public Nullable<System.DateTime> DateOfBirth { get; set; }
        public string ProfilePhoto { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public long CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<long> ModifiedBy { get; set; }
        public string Note { get; set; }
        public Nullable<bool> IsDeleted { get; set; }
        public Nullable<int> Branch_ID { get; set; }
        public Nullable<int> Organization_ID { get; set; }
        public Nullable<int> Account_ID { get; set; }
        public Nullable<int> DepartmentId { get; set; }
    }
}
