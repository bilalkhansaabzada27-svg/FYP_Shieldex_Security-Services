using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
   public class ProductReview
    {
        public long ProductReviewId { get; set; }
        public long ProductId { get; set; }
        public long? UserId { get; set; }
        public string Name { get; set; }
        public string ProductReviews { get; set; }
        public int Quality { get; set; }
        public long Price { get; set; }
        public int Value { get; set; }
        public string NickName { get; set; }
        public string SummaryOfReview { get; set; }
        public bool? IsAproved { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
