using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class GetTaskWithAssigments
    {
        public long TaskID { get; set; }
        public int TaskTypeID { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime DeadLine { get; set; }
        public TimeSpan Time { get; set; }
        public DateTime ClosedDate { get; set; }
        public string Description { get; set; }
        public long ClosedBy { get; set; }
        public string ClosingNote { get; set; }
        public int TaskStatus { get; set; }

        public int TaskAssignments { get; set; }
        public long Assigneto { get; set; }
        public long Assignedby { get; set; }
    }
}
