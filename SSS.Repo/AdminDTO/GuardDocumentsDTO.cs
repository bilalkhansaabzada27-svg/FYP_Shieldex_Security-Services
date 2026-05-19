using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace SSS.Repo.AdminDTO
{
    public class GuardDocumentsDTO
    {
        public int DocumentID { get; set; }
        public int? Organization_ID { get; set; }
        public int? Branch_ID { get; set; }
        public int? DocTypeID { get; set; }
        public int? Guards_ID { get; set; }
        public string DocumentUrl { get; set; }
        public HttpPostedFileBase DocumentPosted { get; set; }
        public string DocumentName { get; set; }
        public DateTime? IssueDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public DateTime? CreateDateTime { get; set; }

        public string TypeTitle { get; set; }
        public string TypeDescription { get; set; }

        public string GuardCode { get; set; }
        public string GuardName { get; set; }
        public string Phone { get; set; }
    }

    public class DocumentTypeDropDTO
    {
        public long DocTypeID { get; set; }
        public string TypeTitle { get; set; }
    }

}
