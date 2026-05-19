using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class Web_StaticPage
    {
        public int StaticPageID { get; set; }
        public int? BranchID { get; set; }
        public int? OrganizationID { get; set; }
        public long? UserId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Heading { get; set; }
        public string BriefDescription { get; set; }
        public string Photo { get; set; }
        public string PageTitle { get; set; }
        public string PageKeyword { get; set; }
        public string PageDescription { get; set; }
        public bool? IsDeleted { get; set; }
        public DateTime? CreatedDate { get; set; }
        public long? Parent_ID { get; set; }
        public string StaicPageImages { get; set; }
    }
}
