using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class EmployeeViolations
    {
        public int EmployeeViolationID { get; set; }
        public int? BranchId { get; set; }
        public int? OrganizationId { get; set; }
        public int? CreatedByUserProfileId { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? GuardId { get; set; }
        public int? ShiftTypeId { get; set; }
        public int? ClientId { get; set; }
        public string EmployeeName { get; set; }
        public DateTime? Date { get; set; }
        public string Site { get; set; }
        public string Shift { get; set; }
        public TimeSpan? Time { get; set; }
        public string Priority_One { get; set; }
        public string Priority_Two { get; set; }
        public string Priority_Three { get; set; }
        public string Description { get; set; }
        public string SupervisorName { get; set; }
        public string Signature { get; set; }
        public string EmployeeSignature { get; set; }
        public string ClientIDandShiftIDandGuardID { get; set; }
        public string clientNameWithShift { get; set; }
    }
}
