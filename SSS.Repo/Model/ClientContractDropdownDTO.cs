using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
   public class ClientContractDropdownDTO
    {
        public int ClientsLocationId { get; set; }
        public long Clients_ID { get; set; }
        public int Branch_ID { get; set; }
        public int Organization_ID { get; set; }
        public string Title { get; set; }
    }
}
