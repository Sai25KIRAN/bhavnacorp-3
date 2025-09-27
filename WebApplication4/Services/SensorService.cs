using WebApplication4.Models;

namespace WebApplication4.Services
{
    public class SensorService : ISensorService
    {
        private readonly List<Sensor> _sensors = new();
        private readonly List<SensorData> _data = new();

        public SensorService()
        {
            // seed 3 sensors
            var s1 = new Sensor { Id = Guid.NewGuid(), Name = "Boiler #1", Location = "Floor A" };
            var s2 = new Sensor { Id = Guid.NewGuid(), Name = "Compressor #2", Location = "Floor B" };
            var s3 = new Sensor { Id = Guid.NewGuid(), Name = "Ambient #3", Location = "Warehouse" };

            _sensors.AddRange(new[] { s1, s2, s3 });

            var now = DateTime.UtcNow;

            // seed some data for last 24 hours: every 2 hours for simplicity
            for (int h = 0; h < 24; h += 2)
            {
                _data.Add(new SensorData { SensorId = s1.Id, TimestampUtc = now.AddHours(-h), TemperatureC = 60 + RandomDouble(-2, 3) });
                _data.Add(new SensorData { SensorId = s2.Id, TimestampUtc = now.AddHours(-h), TemperatureC = 42 + RandomDouble(-1, 2) });
                _data.Add(new SensorData { SensorId = s3.Id, TimestampUtc = now.AddHours(-h), TemperatureC = 25 + RandomDouble(-0.5, 1.5) });
            }
        }

        private static double RandomDouble(double min, double max)
        {
            var r = new Random();
            return r.NextDouble() * (max - min) + min;
        }

        public IEnumerable<Sensor> GetAllSensors() => _sensors;

        public IEnumerable<SensorData> GetSensorData(Guid sensorId)
            => _data.Where(d => d.SensorId == sensorId).OrderBy(d => d.TimestampUtc);

        public SensorData? GetLatestData(Guid sensorId)
            => _data.Where(d => d.SensorId == sensorId).OrderByDescending(d => d.TimestampUtc).FirstOrDefault();

        public double? GetAverageTemperature(Guid sensorId, DateTime fromUtc, DateTime toUtc)
        {
            if (fromUtc > toUtc) return null;

            var samples = _data.Where(d => d.SensorId == sensorId && d.TimestampUtc >= fromUtc && d.TimestampUtc <= toUtc).ToArray();
            if (!samples.Any()) return null;
            return samples.Average(s => s.TemperatureC);
        }

        public void AddSensorData(SensorData d)
        {
            _data.Add(d);
        }
    }
}
