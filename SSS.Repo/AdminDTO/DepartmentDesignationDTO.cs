using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.AdminDTO
{
    public class DepartmentDesignationDTO
    {
        public int Id { get; set; }
        public int DepartmentId { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedByUserId { get; set; }
        public string Description { get; set; }
        public string Name { get; set; }
    }
}
