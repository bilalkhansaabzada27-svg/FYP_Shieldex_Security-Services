using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.AdminDTO
{
    public class ValidateGuardAttendanceLocationDTO
    {
        public int Clients_ID { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string Address { get; set; }
        public int ScheduleMasterId { get; set; }
        public int ClientId { get; set; }
        public int ScheduleDetailId { get; set; }
        public int GuardId { get; set; }
        public double DistanceInMeters { get; set; }
    }
}
