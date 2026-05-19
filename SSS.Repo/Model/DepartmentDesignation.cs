using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class DepartmentDesignation
    {
        public int Id { get; set; }
        public int CreatedByUserId { get; set; }
        public int DepartmentId { get; set; }
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }

    }
}
