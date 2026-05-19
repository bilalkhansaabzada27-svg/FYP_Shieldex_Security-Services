using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class GuardForClient
    {
        public long Guards_ID { get; set; }
        public string GuardName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string GuardType { get; set; }
        public string GuardStatus { get; set; }
        public string Phone { get; set; }
        public string GuardCode { get; set; }
        public String Photo { get; set; }
        public long Clients_ID { get; set; }
        public string ClientCode { get; set; }
        public string ClientTitle { get; set; }
        public int DisplayId { get; set; }
    }
}
