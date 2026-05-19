using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{

    public class VehicleInspectionReport
    {
        public int VehicleInspectionReportID { get; set; }
        public int OrganizationID { get; set; }
        public int BranchID { get; set; }
        public int CreatedByUserProfileID { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime Date { get; set; }
        public string Tour { get; set; }
        public string PlateNo { get; set; }
        public decimal BeginningMileage { get; set; }
        public decimal EndingMileage { get; set; }
        //
        public string DriverSignature { get; set; }
        public string DriverName { get; set; }
        //
        public string SupervisorSignature { get; set; }
        public string SupervisorName { get; set; }
        public string EmployeeName { get; set; }
        public int Guards_ID { get; set; }
        public int Supervisor_Id { get; set; }
    }
}
