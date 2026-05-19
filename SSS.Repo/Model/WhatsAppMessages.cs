using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
  public  class WhatsAppMessages
    {
        public int WhatsAppMessagesId { get; set; }
        public int? OrganizationId { get; set; }
        public int? BranchId { get; set; }
        public int? SentByUserId { get; set; }
        public DateTime? SentDateTime { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Message { get; set; }
        public int guardTypeId { get; set; }
        public string GuardId { get; set; }
    }
}
