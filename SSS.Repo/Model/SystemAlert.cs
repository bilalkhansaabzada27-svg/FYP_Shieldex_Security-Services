using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class SystemAlert
    {
        public long AlertId { get; set; }
        public string AlertMessage { get; set; }
        public int SenderId { get; set; }
        public int SenderSiteId { get; set; }
        public int ReceiverId { get; set; }
        public DateTime AlertDatetime { get; set; }
        public int BranchId { get; set; }
        public int OrganizationId { get; set; }
    }
}
