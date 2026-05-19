using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class JobApplication
    {
        public int ApplicationID { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string EligibleToWorkInUS { get; set; }
        public string ImageUpload { get; set; }
        public string PreferredShifts { get; set; }
        public string FiredFromJob { get; set; }
        public string FiredDetails { get; set; }
        public string WorkExperience { get; set; }
        public string FelonyRecord { get; set; }
        public string CurrentAddress { get; set; }
        public string PhoneNumber { get; set; }
        public string EmailAddress { get; set; }
        public string SecurityGuardLicense { get; set; }
        public string WillingToWorkNightShift { get; set; }
        public string ReasonForSecurityGuardJob { get; set; }
        public string SecuritySkills { get; set; }
        public string LicensesOwned { get; set; }
    }
}
