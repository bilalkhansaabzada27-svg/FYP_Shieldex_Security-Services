using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class DepartmentDTO
    {
        public int Department_ID { get; set; } //  SSS.Repo.Model.DepartmentDTO
        public string Name { get; set; }
        public int OrganizationID { get; set; }
        public int BranchID { get; set; }
        public int PolicyID { get; set; }
    }
}
