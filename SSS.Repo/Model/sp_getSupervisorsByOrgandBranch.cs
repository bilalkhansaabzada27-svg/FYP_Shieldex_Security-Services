using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class sp_getSupervisorsByOrgandBranch
    {
        public int Guards_ID { get; set; }
        public int Organization_ID { get; set; }
        public int Branch_ID { get; set; }
        public string GuradName { get; set; }
        public string GuardCode { get; set; }
    }
}
