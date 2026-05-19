using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class GuardMovementTracking
    {
        public int TrackingID { get; set; }
        public int GuardID { get; set; }
        public string GuardName { get; set; }
        public string GuardCode { get; set; }
        public int ClientID { get; set; }
        public string ClientName { get; set; }
        public int ClientLocationID { get; set; }
        public string LocationName { get; set; }

        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }

        public DateTime TrackingTime { get; set; }
        public string ActivityType { get; set; }
        public string Remarks { get; set; }
    }
}
