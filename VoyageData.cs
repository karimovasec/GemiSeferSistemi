namespace GemiSeferSistemi
{
    public class VoyageData
    {
        public string VesselName { get; set; } = string.Empty;
        public string DeparturePort { get; set; } = string.Empty;
        public string ArrivalPort { get; set; } = string.Empty;
        public double DistanceNM { get; set; }
        public double SpeedKnot { get; set; }

        // Dashboard Properties
        public double CurrentFuelLevel { get; set; } = -1;
        public double CargoLoadPercent { get; set; } = -1;
        public string RiskStatus { get; set; } = string.Empty;
        public string SelectedRouteType { get; set; } = "Original";
    }
}
