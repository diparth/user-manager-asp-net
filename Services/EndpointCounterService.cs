using System.Collections.Concurrent;

namespace UserManagementAPI.Services
{
  public class EndpointCounterService : IEndpointCounterService
  {
    private readonly ConcurrentDictionary<string, int> _endpointCounts = new();

    public void IncrementCount(string endpoint, string method)
    {
      var key = $"{method} {endpoint}";
      _endpointCounts.AddOrUpdate(key, 1, (_, count) => count + 1);
    }

    public Dictionary<string, int> GetAllCounts()
    {
      return new Dictionary<string, int>(_endpointCounts);
    }

    public int GetCount(string endpoint, string method)
    {
      var key = $"{method} {endpoint}";
      return _endpointCounts.TryGetValue(key, out var count) ? count : 0;
    }

    public void Reset()
    {
      _endpointCounts.Clear();
    }
  }
}
