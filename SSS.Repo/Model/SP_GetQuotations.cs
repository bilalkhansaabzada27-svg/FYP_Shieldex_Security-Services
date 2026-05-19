using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
   public class SP_GetQuotations
    {
        public long QuoteId { get; set; }
        public string Name { get; set; }
        public string CompanyName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public int? ServiceId { get; set; }
        public string FacilityType { get; set; }
        public string WeeklySchedule { get; set; }
        public string ServiceDuration { get; set; }
        public string PropertyAddress { get; set; }
        public long Id { get; set; }
        public string ServiceCategoryTitle { get; set; }
    }
}
