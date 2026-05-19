using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class UserCredential
    {
        public string UserName { get; set; }
        public string FatherName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public long UsersProfileType_ID { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string ProfileType { get; set; }
        public int organizationID { get; set; }
        public int BranchID { get; set; }


    }
}
