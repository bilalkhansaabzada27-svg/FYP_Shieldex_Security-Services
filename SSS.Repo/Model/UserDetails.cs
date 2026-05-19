using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class UserDetails
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string IPAddress { get; set; }
        public string MachineName { get; set; }
        public string BrowserName { get; set; }
        public float Latitude { get; set; }
        public float Longitude { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? Branch_ID { get; set; }
        public int? Organization_ID { get; set; }
        public int LogginUserID { get; set; }

    }

}
