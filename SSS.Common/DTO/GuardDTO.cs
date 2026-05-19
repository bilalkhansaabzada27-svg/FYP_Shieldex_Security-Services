using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SSS.EF;
using System.Web;
using System.Web.Mvc;

namespace SSS.Common.DTO
{
    public class GuardDTO
    {
        public bool NotifyViaEmail { get; set; }
        public IEnumerable<SelectListItem> SalaryTypes { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string SalaryType { get; set; }

        public string Form_I9 { get; set; }
        public string Form_W4 { get; set; }

        public string SocialSecurityNumber { get; set; }
        public DateTime SecurityLicenseExpiry { get; set; }

        public long Guards_ID { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public byte GuardsType_ID { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public byte GuardsStatus_ID { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string GuardName { get; set; }
        [Required(ErrorMessage = "This field is required.")]

        public string Email { get; set; }
        [Required(ErrorMessage = "This field is required.")]

        public string Password { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string IdCardNumber { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string FatherName { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string Phone { get; set; }
        public string Gender { get; set; }
        public string GuardCode { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public decimal Pay { get; set; }
        public string JoiningDate { get; set; }
        public string PostOffice { get; set; }
        public string Tehsil { get; set; }
        public string District { get; set; }
        public string PoliceStation { get; set; }
        public string LambardarVerification { get; set; }
        public string PoliceStationVerification { get; set; }
        public string SupervisorReport { get; set; }
        public string Photo { get; set; }
        public HttpPostedFileBase PhotoPosted { get; set; }
        public HttpPostedFileBase Form_I9Posted { get; set; }
        public HttpPostedFileBase Form_W4Posted { get; set; }


        public System.DateTime CreatedDate { get; set; }
        public string SupervisorName { get; set; }
        public string NameOfWitness { get; set; }
        public string WitnessCNIC { get; set; }
        public string WitnessContactNo { get; set; }
        public Nullable<bool> IsDeleted { get; set; }
        public Nullable<int> Branch_ID { get; set; }
        public Nullable<int> Organization_ID { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public decimal EubiRate { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public decimal PessiRate { get; set; }
        public int Account_ID { get; set; }
        public DateTime DateOfBirth { get; set; }
        public Nullable<long> CreatedBy { get; set; }
        public int HeadAccountID { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string Degree { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string Institute { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string CompletionYear { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string AttachedFileTitle { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public HttpPostedFileBase AttachedFile { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string AttachedComments { get; set; }
        public DateTime ExpiryDate { get; set; }

        public string CurrentAddress { get; set; }
        public string PermanentAddress { get; set; }
        public string Religion { get; set; }
        public Nullable<bool> IsExit { get; set; }
        public Nullable<DateTime> ExitDate { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string FirstName { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string LastName { get; set; }
        public bool IsSupervisor { get; set; }
        public HttpPostedFileBase SocialSecurityCard { get; set; }
        public HttpPostedFileBase GovernmentID { get; set; }
        public HttpPostedFileBase SecurityGuardLicense { get; set; }
        public int LeavePolicyId { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public int Designation { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public int Department { get; set; }
        public int UsersProfile_ID { get; set; }
    }
}
