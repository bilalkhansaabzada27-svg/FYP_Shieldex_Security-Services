using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo
{
    public class ClientsContractDetail
    {

        public int ID { get; set; }
        public int ClientsContractDetailId { get; set; }
        public int ContractId { get; set; }
        public string GuardTypeId { get; set; }
        public string ShiftTypeId { get; set; }
        public int NumberofGuards { get; set; }
        public string Gender { get; set; }
        public decimal HourlyRate { get; set; }
        public decimal WHTAmount { get; set; }
    }
}
