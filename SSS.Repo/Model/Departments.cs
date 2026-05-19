using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class Departments
    {
        public int DepartmentId { get; set; }
        public string Name { get; set; }
        public int? OrganizationID { get; set; }
        public int? BranchID { get; set; }
        public int? PolicyID { get; set; }


    }
}
