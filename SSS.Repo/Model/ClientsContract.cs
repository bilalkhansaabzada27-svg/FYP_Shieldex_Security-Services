using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class ClientsContract
    {
        public long Clients_Contract_ID { get; set; }
        public long UsersProfile_ID { get; set; }
        public long Clients_ID { get; set; }
        public byte ContractStatus_ID { get; set; }
        public DateTime StartingDate { get; set; }
        public DateTime EndingDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public decimal HoursRequired { get; set; }
        public string UploadCopy { get; set; }
        public int NumberOfGuardsInNight { get; set; }
        public int NumberOfGuardsInDay { get; set; }
        public string Remarks { get; set; }
        public decimal CivilMaleGuardRateDay { get; set; }
        public int NoOfCivilMaleGuardDay { get; set; }
        public decimal SupervisorMaleGuardRateDay { get; set; }
        public int NoOfSupervisorMaleGuardDay { get; set; }
        public decimal ArmyMaleGuardRateDay { get; set; }
        public int NoOfArmyMaleGuardDay { get; set; }
        public decimal CivilFemaleGuardRateDay { get; set; }
        public int NoOfCivilFemaleGuardDay { get; set; }
        public decimal SupervisorFemaleGuardRateDay { get; set; }
        public int NoOfSupervisorFemaleGuardDay { get; set; }
        public decimal ArmyFemaleGuardRateDay { get; set; }
        public int NoOfArmyFemaleGuardDay { get; set; }
        public decimal CivilMaleGuardRateNight { get; set; }
        public int NoOfCivilMaleGuardNight { get; set; }
        public decimal SupervisorMaleGuardRateNight { get; set; }
        public int NoOfSupervisorMaleGuardNight { get; set; }
        public decimal ArmyMaleGuardRateNight { get; set; }
        public int NoOfArmyMaleGuardNight { get; set; }
        public decimal CivilFemaleGuardRateNight { get; set; }
        public int NoOfCivilFemaleGuardNight { get; set; }
        public decimal SupervisorFemaleGuardRateNight { get; set; }
        public int NoOfSupervisorFemaleGuardNight { get; set; }
        public decimal ArmyFemaleGuardRateNight { get; set; }
        public int NoOfArmyFemaleGuardNight { get; set; }
        public decimal WithHoldTax { get; set; }
        public decimal GST { get; set; }
        public int OrganizationID { get; set; }
        public int BranchID { get; set; }
        public string TaxType { get; set; }

        public decimal? FederalTax { get; set; }
        public decimal? StateTax { get; set; }
        public decimal? CityTax { get; set; }
        //public decimal WHTAmount { get; set; }
    }
}
