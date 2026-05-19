using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SSS.WebUI.Model
{
    public class ReportCommonModel
    {
        public int EmployeeID { get; set; }
        public string SupervisorName { get; set; }

        public string OfficeName { get; set; }

        public int HomePhone { get; set; }

        public int CellPhone { get; set; }
        public string LocationAddress { get; set; }
        public DateTime Date { get; set; }
        public string Shift { get; set; }
        public TimeSpan Time { get; set; }
        public string Site { get; set; }
        public string ReviewedBy { get; set; }

       
        public string Title { get; set; }

        public string FieldSupervisorName { get; set; }

        public string Tour { get; set; }

        public int Plate { get; set; }

        public int beginingMileage { get; set; }

        public int EndingMileage { get; set; }
        public string VehicleBodyCondition { get; set; }

        public string Locationofvehicle { get; set; }

        public int DriversEmployeeNumber { get; set; }

        public int SupervisorEmployeeNumber { get; set; }
        public int EmployeeNumber { get; set; }
        public string post { get; set; }
        public DateTime LastNormalWorkingDay { get; set; }
        public DateTime LeaveDay { get; set; }
        public DateTime ReturnDate { get; set; }

        public DateTime FirstDateReportOnDate { get; set; }
        public string FileUnder { get; set; }

        public string Signature { get; set; }
        public string SecurityOfficerSign { get; set; }
        public string ContractManagerSign { get; set; }


        public string PrintName { get; set; }

        public bool headlights{ get; set; }
        public bool DirectionalSignals { get; set; }
        public bool TailLights { get; set; }
        public bool Tiers { get; set; }
        public bool Battery{ get; set; }
        public bool WindShields { get; set; }
        public bool Wipes { get; set; }
        public bool AirConditioners{ get; set; }
        public bool Horn { get; set; }
        public bool OverHeating { get; set; }
        public bool Oil { get; set; }
        public bool VehicleLeakage { get; set; }
        public bool FuelLevel { get; set; }

        public bool ExteriorCondition { get; set; }
        public bool InteriorCondition { get; set; }
        public bool CurrentFuelLevel { get; set; }
        public bool FuelAdded { get; set; }

        public bool FullDay { get; set; }

        public bool MinimumIncrement { get; set; }

        public bool Documentation { get; set; }
        public bool TimeFromTo { get; set; }
        public string Ifnopleaseindicatereason { get; set; }
        public string Name { get; set; }
    }
}