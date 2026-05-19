using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace SSS.Repo.Model
{
    public class ShiftProof
    {
        public int ShiftProofID { get; set; }

        public int GuardID { get; set; }

        public int ShiftID { get; set; }

        public int ClientID { get; set; }
        public int BranchID { get; set; }

        public int OrganizationID { get; set; }

        public string PictureURL { get; set; }

        public DateTime UploadTimestamp { get; set; } = DateTime.Now;

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

        public string ProffStatus { get; set; }
        public string DisplayId { get; set; }

    }
    public class CreateShiftProof
    {
        public int GuardID { get; set; }
        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }
        public HttpPostedFileBase PictureURL { get; set; }

        public int BranchID { get; set; }

        public int OrganizationID { get; set; }
    }
}
