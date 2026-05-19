using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class SP_PatrolWithMovement
    {
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public string Address { get; set; }
        public int PatrolID { get; set; }
        public int GuardID { get; set; }
        public int MovementID { get; set; }
        public string GuardName { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public string Location { get; set; }
        public TimeSpan PatrolStartTime { get; set; }
        public TimeSpan PatrolEndTime { get; set; }
        public string PatrolStatus { get; set; }
        public string Remarks { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
