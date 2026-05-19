using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class IncidentReport
    {
        public int IncidentReportID { get; set; }
        public string PriorityCode { get; set; }
        public string FacilityType { get; set; }
        public int? Branch_ID { get; set; }
        public int? Organization_ID { get; set; }
        public int? CreatedByUserId { get; set; }
        public DateTime? Date { get; set; }
        public DateTime? Date_footer { get; set; }
        public string DayOfTheWeek { get; set; }
        public TimeSpan? Time { get; set; }
        public string Facility { get; set; }
        public string Post { get; set; }
        public string TypeOfIncident { get; set; }
        public string ReportPreparedBy { get; set; }
        public string Title { get; set; }
        public string Signature { get; set; }
        public string PagesInReport { get; set; }
        public int? PageNumber { get; set; }
        public string PersonsInvolved { get; set; }
        public bool? BriefDescriptionInformationOnAdditionalPage { get; set; }
        public bool? EmergencyInformationOnAdditionalPage { get; set; }
        public bool? InjuriesInformationOnAdditionalPage { get; set; }
        public string ReportReviewedByPrint { get; set; }
        public bool? SecurityDirectorPeaceOfficerCorporateOfficer { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        
        public string BriefDescription { get; set; }
        
        public string EmergencyResponders { get; set; }
        
        public string Discription_CorporateOfficerOnly { get; set; }
        public long? Guards_ID { get; set; }
       
        public string InjuriesDescription { get; set; }
        public string GuardName { get; set; }
    }
}
