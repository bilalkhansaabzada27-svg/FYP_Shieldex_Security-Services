using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
   public class Testimonial
    {
        public int TestimonialId { get; set; }
        public string Name { get; set; }
        public string Role { get; set; }
        public string Message { get; set; }
        public string ImageURL { get; set; }
    }
}
