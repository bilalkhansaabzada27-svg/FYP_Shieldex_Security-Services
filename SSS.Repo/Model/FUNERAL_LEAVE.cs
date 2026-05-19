using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{

    public class FUNERAL_LEAVE
    {
        public int GuardsLeaveId { get; set; } 
        public string OfficeName { get; set; }
        public int? EmployeeNumber { get; set; }
        public int? HomePhone { get; set; }
        public int? CellNumber { get; set; }
        public string SiteName { get; set; }
        public string Post { get; set; }
        public string LocationAddress { get; set; }
        public string LastNormalWorkingDay { get; set; }
        public string LeaveDay { get; set; }
        public string ReturnedDate { get; set; }
        public string FirstDateReportOnDate { get; set; }
        public string SecurityOfficerSignature { get; set; }
        public string SecurityOfficerDate { get; set; }
        public string OperationContractManager { get; set; }
        public string OperationContractDate { get; set; }
    }



}
