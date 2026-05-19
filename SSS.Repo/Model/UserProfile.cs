using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class UserProfile
    {
        public int Guards_ID { get; set; }
        public int GuardsType_ID { get; set; }
        public long UsersProfile_ID { get; set; }
        public int UsersProfileType_ID { get; set; }
        public int UsersProfileStatus_ID { get; set; }
        public string ProfileType { get; set; }
        public string ProfileStatus { get; set; }
        public string UserName { get; set; }
        public string ProfileCode { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string ProfilePhoto { get; set; }
        public DateTime CreatedDate { get; set; }
        public int Organization_ID { get; set; }
        public int Branch_ID { get; set; }
    }


}
