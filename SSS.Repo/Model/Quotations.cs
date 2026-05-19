using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class Quotations
    {
        public long QuoteId { get; set; }
        public string Name { get; set; }
        public string CompanyName { get; set; }
        public string Email { get; set; }
        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^\(\d{3}\) \d{3}-\d{4}$",
    ErrorMessage = "Enter a valid US phone number in format (123) 456-7890.")]
        public string Phone { get; set; }
        public int? ServiceId { get; set; }
        public string FacilityType { get; set; }
        public string WeeklySchedule { get; set; }
        public string ServiceDuration { get; set; }
        public string PropertyAddress { get; set; }
    }
}
