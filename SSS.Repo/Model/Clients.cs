using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
   public class Clients
    {
        public bool NotifyViaEmail { get; set; }

        public long Clients_ID { get; set; }
        public byte ClientsType_ID { get; set; }
        public string Title { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string ClientCode { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public string CNIC { get; set; }
        public int Branch_ID { get; set; }
        public int Organization_ID { get; set; }
        public int AccountID { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string ContactPerson { get; set; }
        public string ContactPersonMobile { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public int HeadAccountID { get; set; }
        public float DistanceInMeters { get; set; }
        public long UsersProfile_ID { get; set; }
        public string ClientLogo { get; set; }
        public string ClientNumber { get; set; }
        public string ZipCode { get; set; }
        public string State { get; set; }
        public string Country { get; set; }

    }
}
