using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class ServiceImage
    {
        public int ServiceImageId { get; set; }
        public int ServiceId { get; set; }
        public string Title { get; set; }
        public string ImageURL { get; set; }
    }
}
