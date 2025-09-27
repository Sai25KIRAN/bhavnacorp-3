using WebApplication4.Models;

namespace WebApplication4.Services
{
    public interface ISensorService
    {
        IEnumerable<Sensor> GetAllSensors();
        IEnumerable<SensorData> GetSensorData(Guid sensorId);
        SensorData? GetLatestData(Guid sensorId);
        double? GetAverageTemperature(Guid sensorId, DateTime fromUtc, DateTime toUtc);
        // helper to seed/insert data (for example simulating incoming data)
        void AddSensorData(SensorData d);
    }
}
