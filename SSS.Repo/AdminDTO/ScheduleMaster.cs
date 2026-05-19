using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.AdminDTO
{
    public class ScheduleMaster
    {
        public long ScheduleMasterId { get; set; }  // SSS.Repo.AdminDTO.ScheduleMaster
        public long ClientId { get; set; }
        public int BranchID { get; set; }
        public int OrganizationID { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public int ShiftsTypeId { get; set; }
        public string Remarks { get; set; }
        public DateTime CreatedDate { get; set; }
        public long CreatedBy { get; set; }
        public long ClientsLocationId { get; set; }
    }
}
