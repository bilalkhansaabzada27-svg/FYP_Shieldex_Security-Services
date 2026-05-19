using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Common.DTO
{
    public class ScheduleDTO
    {
        public string DisplayId { get; set; } 
        public long ClientsLocationId { get; set; }
        public long ScheduleMasterID { get; set; }
        public long Clients_ID { get; set; }
        public string ClientDateFrom { get; set; }
        public string ClientDateTo { get; set; }
        public int ClientShiftsTypeId { get; set; }
        public string GuardDateFrom { get; set; }
        public string GuardDateTo { get; set; }
        public int GuardShiftsTypeId { get; set; }
        public string Remarks { get; set; }
        public long CreatedBy { get; set; }
        public int BranchID { get; set; }
        public int OrganizationID { get; set; }
        public System.DateTime CreatedDate { get; set; }
    }
}
