namespace DashboardData.Services;

public class UserCounterService
{
    public int Count { get; private set; }

    public void Increment()
    {
        Count++;
    }
}