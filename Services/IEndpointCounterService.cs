namespace UserManagementAPI.Services
{
  public interface IEndpointCounterService
  {
    void IncrementCount(string endpoint, string method);
    Dictionary<string, int> GetAllCounts();
    int GetCount(string endpoint, string method);
    void Reset();
  }
}
