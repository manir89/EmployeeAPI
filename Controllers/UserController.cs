using aspnetcore.Data;
using aspnetcore.Models;
using Microsoft.AspNetCore.Mvc;

namespace aspnetcore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : Controller
    {
        private readonly ApplicationDbContext _context;
        public UserController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetUsers()
        {
            var users = _context.ClientUsers.ToList();
            return Ok(users);
        }
        [HttpPost]
        public IActionResult CreateUser(ClientUser user)
        {
            _context.ClientUsers.Add(user);
            _context.SaveChanges();
            return Ok(user);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, ClientUser user)
        {
            var users = _context.ClientUsers.Find(id);
            if (users == null)
                return NotFound();
            users.UserName = user.UserName;
            users.UserEmail = user.UserEmail;
            users.MobileNo = user.MobileNo;
            _context.SaveChanges();
            return Ok(users);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            var user = _context.ClientUsers.Find(id);
            if (user == null)
                return NotFound();
            _context.ClientUsers.Remove(user);
            _context.SaveChanges();
            return Ok("Deleted Successfully");
        }

    }
}
