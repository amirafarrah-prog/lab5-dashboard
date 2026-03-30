using DashboardData.Models;
namespace DashboardData.Services;
public class SensorService : ISensorService
{
    private List<SensorData> _sensors = new()
    {
        new SensorData { Name = "Temp_LivingRoom", Value = 22.5 },
        new SensorData { Name = "Hum_Kitchen", Value = 45.0 },
        new SensorData { Name = "CO2_Office", Value = 800 },
        new SensorData { Name = "Temp_Office", Value = 24.0 },
        new SensorData { Name = "Temp_Outdoor", Value = 12.0 }
    };
    public async Task<List<SensorData>> GetSensorsAsync()
    {
        await Task.Delay(2000);
        return _sensors;
    }

    public void AddSensor(SensorData sensor)
    {
        _sensors.Add(sensor);
    }
}
