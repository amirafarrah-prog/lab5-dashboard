using DashboardData.Models;

namespace DashboardData.Services
{
    public interface ISensorService
    {
        Task<List<SensorData>> GetSensorDataAsync();
        Task AddSensorAsync(SensorData sensorData);
        Task<List<SensorData>> GetCriticalSensorsAsync(double threshold);

        Task<int> GetTotalCountAsync();
        Task<double> GetAverageValueAsync();
        Task<double> GetMaxValueAsync();
    }
}