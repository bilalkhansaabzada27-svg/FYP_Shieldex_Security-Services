using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class GuardsOnDutyDto
    {
        public string GuardTypeName { get; set; }
        public int GuardCount { get; set; }
        public int FieldSupervisors { get; set; }
        public int ShiftSupervisors { get; set; }
        public int SecurityGuards { get; set; }
        public int Dispatchers { get; set; }
    }
}
