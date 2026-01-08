using UserManagementAPI.Models;

namespace UserManagementAPI.Services
{
  public class UserService : IUserService
  {
    // Static list to act as a database (data persists while app runs)
    private static readonly List<User> _users = new List<User>();
    private static int _nextId = 1;

    public List<User> GetAll() => _users;

    public User? GetById(int id) => _users.FirstOrDefault(u => u.Id == id);

    public User Add(User user)
    {
      // Check if email already exists
      if (_users.Any(u => u.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase)))
      {
        throw new InvalidOperationException("A user with this email already exists");
      }

      user.Id = _nextId++;
      _users.Add(user);
      return user;
    }

    public void Update(User user)
    {
      var existingUser = GetById(user.Id);
      if (existingUser != null)
      {
        // Check if email is being changed to one that already exists
        var emailExists = _users.Any(u =>
          u.Id != user.Id &&
          u.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase));

        if (emailExists)
        {
          throw new InvalidOperationException("A user with this email already exists");
        }

        existingUser.FirstName = user.FirstName;
        existingUser.LastName = user.LastName;
        existingUser.Email = user.Email;
      }
    }

    public void Delete(int id)
    {
      var user = GetById(id);
      if (user != null)
      {
        _users.Remove(user);
      }
    }
  }
}