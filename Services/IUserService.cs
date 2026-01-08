using UserManagementAPI.Models;

namespace UserManagementAPI.Services
{
  public interface IUserService
  {
    List<User> GetAll();
    User? GetById(int id);
    User Add(User user);
    void Update(User user);
    void Delete(int id);
  }
}