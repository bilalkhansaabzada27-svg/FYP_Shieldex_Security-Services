using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace SSS.Repo.AdminDTO
{
    public class ClientsV1DTO
    {

        public HttpPostedFileBase PhotoPosted { get; set; }

        public bool NotifyViaEmail { get; set; }

        public long Clients_ID { get; set; }        
        public byte ClientsType_ID { get; set; }
        public string Title { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string Email { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string Password { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string Phone { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string ClientCode { get; set; }
        public string City { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string Address { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public string CNIC { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public int Branch_ID { get; set; }
        public int Organization_ID { get; set; }
        public int AccountID { get; set; }
        public int HeadAccountID { get; set; }
        public long CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public string ContactPerson { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string ContactPersonMobile { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public float DistanceInMeters { get; set; }
        public string ZipCode { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string State { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string Country { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string ClientLogo { get; set; }
        public string ClientNumber { get; set; }
    }
}
