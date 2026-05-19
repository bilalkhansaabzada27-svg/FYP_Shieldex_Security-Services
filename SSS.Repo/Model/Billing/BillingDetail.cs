using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model.Billing
{
    // by aj
    public class BillingDetail
    {
        public decimal? FederalTax { get; set; }
        public decimal StateTax { get; set; }
        public decimal? CityTax { get; set; }


        public long BillingDetail_ID { get; set; }
        public long BillingHead_ID { get; set; }
        public long Client_ID { get; set; }
        public decimal NetTotal { get; set; }
        public decimal? GrandTotalWithTax { get; set; }
        public decimal? GST { get; set; }
        public decimal? WithHoldTax { get; set; }
        public string TaxType { get; set; }
        public string GuardTypeId { get; set; }
        public string ShiftTypeId { get; set; }
        public int? NumberofGuards { get; set; }
        public string Gender { get; set; }
        public decimal? HourlyRate { get; set; }
    }

}
