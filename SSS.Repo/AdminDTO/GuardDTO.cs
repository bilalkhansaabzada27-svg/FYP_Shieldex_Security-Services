using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.AdminDTO
{
    public class GuardDTO
    {
        public int Guards_ID { get; set; }
        public DateTime SecurityLicenseExpiry { get; set; }

        public byte GuardsType_ID { get; set; }
        public byte GuardsStatus_ID { get; set; }
        public string GuardName { get; set; }
        public string IdCardNumber { get; set; }
        public string FatherName { get; set; }
        public string Phone { get; set; }
        public string Gender { get; set; }
        public string GuardCode { get; set; }
        public decimal Pay { get; set; }
        public DateTime JoiningDate { get; set; }
        public string PostOffice { get; set; }
        public string Tehsil { get; set; }
        public string District { get; set; }
        public string PoliceStation { get; set; }
        public string LambardarVerification { get; set; }
        public string PoliceStationVerification { get; set; }
        public string SupervisorReport { get; set; }
        public string Photo { get; set; }
        public DateTime CreatedDate { get; set; }
        public string SupervisorName { get; set; }
        public string NameOfWitness { get; set; }
        public string WitnessCNIC { get; set; }
        public string WitnessContactNo { get; set; }
        public bool IsDeleted { get; set; }
        public int Branch_ID { get; set; }
        public int Organization_ID { get; set; }
        public decimal EubiRate { get; set; }
        public decimal PessiRate { get; set; }
        public int Account_ID { get; set; }
        public DateTime DateOfBirth { get; set; }
        public long CreatedBy { get; set; }
        public string CurrentAddress { get; set; }
        public string PermanentAddress { get; set; }
        public string Religion { get; set; }
        public long UsersProfile_ID { get; set; }


    }

    public class ScheduleDetailGuardAndClientDTO
    {
        public long ScheduleDetailId { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public string GuardShift { get; set; }
        public string ClientCode { get; set; }
        public string Client { get; set; }
        public string GuardCode { get; set; }
        public string GuardName { get; set; }
        public int ContractedDay { get; set; }
        public int ContractedNight { get; set; }
        public int ScheduleDay { get; set; }
        public int ScheduleCount { get; set; }
        public TimeSpan ShiftStartTime { get; set; }
        public TimeSpan ShiftEndTime { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
    }

}
