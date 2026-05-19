using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class GuardsAttachment
    {
        // SSS.Repo.Model.GuardsAttachment
        public int ID { get; set; }
        public long GuardsAttachments_ID { get; set; }
        public long Guards_ID { get; set; }
        public string Title { get; set; }
        public string Attached { get; set; }
        public string Comments { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}
