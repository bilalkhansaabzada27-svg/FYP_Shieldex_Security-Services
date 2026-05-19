using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class GetAllLocationsForDropDown
    {
        public long UsersProfile_ID { get; set; }
        public string UserName { get; set; }
        public string ProfilePhoto { get; set; }
        public string ProfileType { get; set; }
        public string ProfileStatus { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public Nullable<int> GuardsTotal { get; set; }
        public Nullable<int> ClientTotal { get; set; }
    }
}
