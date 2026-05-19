using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class FieldSupervisorReport
    {
        public int FieldSupervisorReportID { get; set; }
        public string SupervisorName { get; set; }
        public string SupervisorSignature { get; set; }  
        public DateTime CreatedDate { get; set; }
        public TimeSpan ShiftFrom { get; set; }
        public TimeSpan ShiftTo { get; set; }
        public string GuardName { get; set; }
        public string Location { get; set; }
        public string UniformAppearance { get; set; }
        public string PostAppearance { get; set; }
        public string EquipmentCondition { get; set; }
        public string PaperKnowledge { get; set; }
        public string PerformsDuty { get; set; }
        public TimeSpan TimeIn { get; set; }
        public TimeSpan TimeOut { get; set; }
        public string RadioNumber { get; set; }
        public string GuardSignature { get; set; }
        public string Comments { get; set; } 
        public string ReviewedBy { get; set; }
        public int Guards_ID { get; set; }
        public int Supervisor_Id { get; set; }
        public int OrganizationId { get; set; }
        public int BranchId { get; set; }
    }
}
