using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.AdminDTO
{
    public class SystemNotificationDTO
    {
        public int SystemNotificationID { get; set; }
        public int OrganizationID { get; set; }
        public int BranchID { get; set; }
        public int CreatedByUserId { get; set; }
        public string Message { get; set; }
        public int AssignedToUserId { get; set; }
        public string NotificationType { get; set; }
        public DateTime CreateDateTime { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserName { get; set; }
    }
}
