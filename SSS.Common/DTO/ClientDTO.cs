using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Common.DTO
{
    public class ClientDTO
    {
        public long Clients_ID { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public byte ClientsType_ID { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string Title { get; set; }
        public string Email { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string Phone { get; set; }
        public string ClientCode { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string City { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string Address { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string CNIC { get; set; }
        public int Branch_ID { get; set; }
        public int Organization_ID { get; set; }
        public int AccountID { get; set; }
        public int HeadAccountID { get; set; }
        public long CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string ContactPerson { get; set; }
        public string ContactPersonMobile { get; set; }
    }
}
