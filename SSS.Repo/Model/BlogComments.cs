using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class BlogComments
      {
        public long Id { get; set; }
        public long? BlogId { get; set; }
        public string Comments { get; set; }
        public DateTime? CreatedDate { get; set; }
        public long? UserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Website { get; set; }
        public bool? IsApproved { get; set; }
    }
}
