using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        // In-memory user list
        private static readonly List<User> users = new List<User>();
        private static int nextId = 1;

        // Email validation regex
        private readonly Regex emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

        // GET: api/users
        [HttpGet]
        public ActionResult<IEnumerable<User>> Get()
        {
            return Ok(users);
        }

        // GET: api/users/{id}
        [HttpGet("{id}")]
        public ActionResult<User> Get(int id)
        {
            try
            {
                var user = users.FirstOrDefault(u => u.Id == id);
                if (user == null)
                    return NotFound(new { message = $"User with ID {id} not found." });

                return Ok(user);
            }
            catch
            {
                return StatusCode(500, new { message = "An error occurred while retrieving the user." });
            }
        }

        // POST: api/users
        [HttpPost]
        public ActionResult<User> Post([FromBody] User user)
        {
            if (user == null)
                return BadRequest(new { message = "User data cannot be null." });

            if (string.IsNullOrWhiteSpace(user.FirstName) || string.IsNullOrWhiteSpace(user.LastName))
                return BadRequest(new { message = "First name and last name are required." });

            if (!emailRegex.IsMatch(user.Email))
                return BadRequest(new { message = "Invalid email format." });

            try
            {
                user.Id = nextId++;
                users.Add(user);
                return CreatedAtAction(nameof(Get), new { id = user.Id }, user);
            }
            catch
            {
                return StatusCode(500, new { message = "An error occurred while creating the user." });
            }
        }

        // PUT: api/users/{id}
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] User updatedUser)
        {
            if (updatedUser == null)
                return BadRequest(new { message = "User data cannot be null." });

            if (string.IsNullOrWhiteSpace(updatedUser.FirstName) || string.IsNullOrWhiteSpace(updatedUser.LastName))
                return BadRequest(new { message = "First name and last name are required." });

            if (!emailRegex.IsMatch(updatedUser.Email))
                return BadRequest(new { message = "Invalid email format." });

            try
            {
                var user = users.FirstOrDefault(u => u.Id == id);
                if (user == null)
                    return NotFound(new { message = $"User with ID {id} not found." });

                user.FirstName = updatedUser.FirstName;
                user.LastName = updatedUser.LastName;
                user.Email = updatedUser.Email;
                user.Role = updatedUser.Role;

                return NoContent();
            }
            catch
            {
                return StatusCode(500, new { message = "An error occurred while updating the user." });
            }
        }

        // DELETE: api/users/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var user = users.FirstOrDefault(u => u.Id == id);
                if (user == null)
                    return NotFound(new { message = $"User with ID {id} not found." });

                users.Remove(user);
                return NoContent();
            }
            catch
            {
                return StatusCode(500, new { message = "An error occurred while deleting the user." });
            }
        }
    }
}
