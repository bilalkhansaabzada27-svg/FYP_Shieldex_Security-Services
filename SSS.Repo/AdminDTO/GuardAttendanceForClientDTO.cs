using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.AdminDTO
{
    public class GuardAttendanceForClientDTO
    {
        public int Guards_ID { get; set; }
        public int Clients_ID { get; set; }
        public DateTime CheckInTime { get; set; }
        public DateTime CheckOutTime { get; set; }
        public decimal HoursWorked { get; set; }
        public string GuardName { get; set; }
        public string Phone { get; set; }
        public string Gender { get; set; }
        public string GuardCode { get; set; }
        public decimal Pay { get; set; }
        public DateTime JoiningDate { get; set; }
        public string PostOffice { get; set; }
        public string Photo { get; set; }

    }
}
