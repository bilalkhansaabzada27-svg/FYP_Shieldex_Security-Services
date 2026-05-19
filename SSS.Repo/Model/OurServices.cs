using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
   public class OurServices
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public long? ParentId { get; set; }
        public int? SNO { get; set; }
        public string ImageURL { get; set; }
        public string PageTitle { get; set; }
        public string PageKeyWords { get; set; }
        public string PageDescription { get; set; }
        public long? ServicesCategoryId { get; set; }
    }
}
