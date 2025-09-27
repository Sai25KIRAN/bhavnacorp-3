namespace WebApplication4.Models
{
    public class SensorData
    {
        public Guid SensorId { get; set; }
        public DateTime TimestampUtc { get; set; } // store UTC
        public double TemperatureC { get; set; }
    }
}
