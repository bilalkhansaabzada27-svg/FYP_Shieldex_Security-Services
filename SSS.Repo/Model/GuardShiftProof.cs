using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace SSS.Repo.Model
{
    public class GuardShiftProof
    {
        public int ShiftProofID { get; set; } // Primary Key
        public int GuardID { get; set; } // Foreign Key for the Guard/User
        public int ShiftID { get; set; } // Foreign Key for the Shift
        public int ClientID { get; set; } // Foreign Key for the Client
        public string PictureURL { get; set; } // URL or path for the uploaded picture
        public HttpPostedFileBase PostedPictureURL { get; set; } // URL or path for the uploaded picture
        public string DisplayId { get; set; } // URL or path for the uploaded picture
        public DateTime UploadTimestamp { get; set; } // Timestamp of the upload
        public decimal? Latitude { get; set; } // Latitude value (optional)
        public decimal? Longitude { get; set; } // Longitude value (optional)
        public string ProofStatus { get; set; }
    }
}
