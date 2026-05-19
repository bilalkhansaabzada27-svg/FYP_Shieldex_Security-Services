using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model.Billing
{
    public class BillingDetailViewModel
    {
        public decimal GST { get; set; }
        public long WithHoldTax { get; set; }

        public long FederalTax { get; set; }
        public long StateTax { get; set; }
        public long CityTax { get; set; }

        public string TaxType { get; set; }


        public long BillingHead_ID { get; set; }
        public DateTime BillFromDate { get; set; }
        public DateTime BillToDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public long Clients_ID { get; set; }
        public string Title { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string GuardTypeId { get; set; }
        public string ShiftTypeId { get; set; }
        public int NumberofGuards { get; set; }
        public string Gender { get; set; }
        public decimal HourlyRate { get; set; }
    }

}
