namespace HastaneRandevuSimulasyonu.Models
{
    public class HospitalLocation
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }

    public class HospitalConnection
    {
        public int Id { get; set; }
        public int FromLocationId { get; set; }
        public HospitalLocation? FromLocation { get; set; }

        public int ToLocationId { get; set; }
        public HospitalLocation? ToLocation { get; set; }

        public double DistanceMeters { get; set; }
    }
}