using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
   public class Products
    {
        public long ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public decimal? Discount { get; set; }
        public string ProductImage { get; set; }
        public long? UserId { get; set; }
        public long CategoryId { get; set; }
        public bool? IsFeatured { get; set; }
        public string ProductDescription { get; set; }
        public string BriefDescription { get; set; }
        public string PageTitle { get; set; }
        public string PageKeyword { get; set; }
        public string PageDescription { get; set; }
        public long? BrandId { get; set; }
        public bool? IsTrendy { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsDeleted { get; set; }
        public int? NoOfViews { get; set; }
        public decimal? ShipmentFee { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string Delivery { get; set; }
        public string ReturnPolicy { get; set; }
        public string Size_Fit { get; set; }
        public int? UpdatedBy { get; set; }
        public int? ProductStatusId { get; set; }
        public string YoutubeScript { get; set; }
        public string YoutubeVideoScripts { get; set; }
        public string Dimensions { get; set; }
        public int DiscountPer { get; set; }
        public decimal? PriceVendor { get; set; }
    }
}
