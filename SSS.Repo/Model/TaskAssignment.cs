using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class TaskAssignment
    {
        public int TaskAssignments { get; set; }
        public long TaskID { get; set; }
        public long Assigneto { get; set; }
        public long Assignedby { get; set; }
    }
}
