using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class StaffList
    {
        public long GuardID { get; set; }
        public string GuardCode { get; set; }
        public string GuardName { get; set; }
        public string FatherName { get; set; }
        public byte GuardsTypeID { get; set; }
        public string TypeTitle { get; set; }
        public string District { get; set; }
        public string Tehsil { get; set; }
        public string CurrentAddress { get; set; }
        public string PermanentAddress { get; set; }
        public string Religion { get; set; }
        public string NameOfWitness { get; set; }
        public string WitnessCNIC { get; set; }
        public string WitnessContactNo { get; set; }
        public string SupervisorName { get; set; }
        public byte GuardsStatusID { get; set; }
        public string StatusTitle { get; set; }
        public string Gender { get; set; }
        public string IdCardNumber { get; set; }
        public Nullable<System.DateTime> DateOfBirth { get; set; }
        public decimal Pay { get; set; }
        public string Phone { get; set; }
        public Nullable<System.DateTime> JoiningDate { get; set; }
        public string Photo { get; set; }
        public Nullable<System.DateTime> ExitDate { get; set; }
        public string LambardarVerification { get; set; }
        public string SupervisorReport { get; set; }
        public string PoliceStationVerification { get; set; }
        public Nullable<decimal> EubiRate { get; set; }
        public Nullable<decimal> PessiRate { get; set; }
        public string PostOffice { get; set; }
        public string PoliceStation { get; set; }
        public int LeavePolicyId { get; set; }
        public int Designation { get; set; }
        public int Department { get; set; }
    }
}
