using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI.Data;
using WebAPI.Models;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly DataContext _context;

        public UsersController(DataContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        {
            var users = await _context.Users.ToListAsync();
            return Ok(users);
        }
        [HttpPost]
        public async Task<ActionResult<User>> AddUser(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(user);
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUsersName()
        {
            var username = await _context.Users.ToListAsync();
            return Ok(username);
        }
        [HttpPost]
        public async Task<ActionResult<User>> UserName(User username)
        {
            _context.Users.Add(username);
            await _context.SaveChangesAsync();

            return Ok(username);
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUsersPassword()
        {
            var password = await _context.Users.ToListAsync();
            return Ok(password);
        }
        [HttpPost]
        public async Task<ActionResult<User>> Password(User password)
        {
            _context.Users.Add(password);
            await _context.SaveChangesAsync();

            return Ok(password);
        }
    }
}

