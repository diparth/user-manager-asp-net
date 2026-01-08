using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;
using UserManagementAPI.Services;

namespace UserManagementAPI.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  public class UsersController : ControllerBase
  {
    private readonly IUserService _userService;

    // Constructor Injection: The app gives us the service automatically
    public UsersController(IUserService userService)
    {
      _userService = userService;
    }

    // GET: api/users
    [HttpGet]
    public ActionResult<List<User>> GetAll()
    {
      return Ok(_userService.GetAll());
    }

    // GET: api/users/{id}
    [HttpGet("{id}")]
    public ActionResult<User> GetById(int id)
    {
      var user = _userService.GetById(id);
      if (user == null)
      {
        return NotFound(new { error = $"User with ID {id} not found" });
      }
      return Ok(user);
    }

    // POST: api/users
    [HttpPost]
    public ActionResult<User> Create(User user)
    {
      // Check if model state is valid
      if (!ModelState.IsValid)
      {
        return BadRequest(new
        {
          error = "Validation failed",
          errors = ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage)
            .ToList()
        });
      }

      try
      {
        var createdUser = _userService.Add(user);
        return CreatedAtAction(nameof(GetById), new { id = createdUser.Id }, createdUser);
      }
      catch (InvalidOperationException ex)
      {
        return Conflict(new { error = ex.Message });
      }
    }

    // PUT: api/users/{id}
    [HttpPut("{id}")]
    public IActionResult Update(int id, User user)
    {
      if (id != user.Id)
      {
        return BadRequest(new { error = "ID in URL does not match ID in request body" });
      }

      // Check if model state is valid
      if (!ModelState.IsValid)
      {
        return BadRequest(new
        {
          error = "Validation failed",
          errors = ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage)
            .ToList()
        });
      }

      var existingUser = _userService.GetById(id);
      if (existingUser == null)
      {
        return NotFound(new { error = $"User with ID {id} not found" });
      }

      try
      {
        _userService.Update(user);
        return NoContent();
      }
      catch (InvalidOperationException ex)
      {
        return Conflict(new { error = ex.Message });
      }
    }

    // DELETE: api/users/{id}
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
      var existingUser = _userService.GetById(id);
      if (existingUser == null)
      {
        return NotFound(new { error = $"User with ID {id} not found" });
      }

      _userService.Delete(id);
      return NoContent();
    }
  }
}