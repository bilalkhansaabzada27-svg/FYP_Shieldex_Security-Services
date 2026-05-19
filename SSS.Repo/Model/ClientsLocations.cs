using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class ClientsLocations
    {
        public string ClientName { get; set; }
        public long ClientsLocationId { get; set; }
        public long Clients_ID { get; set; }
        public string Name { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public double DistanceInMeters { get; set; }
        public int OrganizationID { get; set; }
        public int BranchID { get; set; }

        public DateTime? StartTime { get; set; } 
        public DateTime? EndTime { get; set; }
        public string FirstName { get; set; } // max length will be 100
        public string LastName { get; set; } // max length will be 100
        public string Email { get; set; } // max length will be 100
        public string Phone { get; set; }
        public string Whatsapp { get; set; }
        public string MobileNumber { get; set; }
        public int PoliceStationId { get; set; }
    }
}
