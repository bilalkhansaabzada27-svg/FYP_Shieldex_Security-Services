using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.AdminDTO
{
    public class ProfitLossDTO
    {
        public int AccountID { get; set; }
        public string AccountName { get; set; }
        public string UserName { get; set; }
        public string AccountClass { get; set; }
        public string EntryDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Type { get; set; }
    }

}
