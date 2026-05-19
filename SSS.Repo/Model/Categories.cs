using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
   public class Categories
    {
        public long CategoryId { get; set; }
        public string CategoryTitle { get; set; }
        public string CategoryDescription { get; set; }
        public long? ParentCategoryId { get; set; }
        public bool? Flag { get; set; }
        public string PageTitle { get; set; }
        public string PageDescription { get; set; }
        public string PageKeyword { get; set; }
        public long UserId { get; set; }
        public string Faicon { get; set; }
        public string Photo { get; set; }
        public bool? IsFeatured { get; set; }
        public int? NoOfViews { get; set; }
        public int? SNO { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsDeleted { get; set; }
        public bool? IsShowMenu { get; set; }
        public decimal? VAT { get; set; }
        public string SizeGuide { get; set; }
        public bool? ShowAtHomePage { get; set; }
        public string Delivery { get; set; }
        public string ReturnPolicy { get; set; }
    }
}
