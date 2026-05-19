using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{

    public class VehicleInspectionItem
    {
        public int VehicleInspectionItemID { get; set; }
        public bool? Headlights { get; set; }
        public bool? DirectionalSignals { get; set; }
        public bool? TailLights { get; set; }
        public bool? Tires { get; set; }
        public bool? Battery { get; set; }
        public bool? Windshield { get; set; }
        public bool? Wipers { get; set; }
        public bool? AirConditioner { get; set; }
        public bool? Horn { get; set; }
        public bool? Overheating { get; set; }
        public bool? Oil { get; set; }
        public bool? VehicleLeakage { get; set; }
        public string FuelLevel { get; set; }
        public bool? ExteriorCondition { get; set; }
        public bool? InteriorCondition { get; set; }
        public string VehicleBodyCondition { get; set; }
        public string LocationVehicle { get; set; }
        public string CurrentFuelLevel { get; set; }
        public string Comments { get; set; }
        public int VehicleInspectionReportID { get; set; }
        public int Guards_ID { get; set; }
    }
}
