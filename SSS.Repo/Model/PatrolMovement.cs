using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class PatrolMovement
    {
        public int MovementID { get; set; }
        public int? PatrolID { get; set; }
        public int GuardID { get; set; }
        public DateTime Timestamp { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public string Remarks { get; set; }
    }
}
