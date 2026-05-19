using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class PoliceStation
    {
        public int PoliceStationsId { get; set; }
        public int OrganizationId { get; set; }
        public string Name { get; set; }
        public string City { get; set; }
        public string StateOrProvince { get; set; }
        public string Address { get; set; }
        public string Country { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
    }
}
