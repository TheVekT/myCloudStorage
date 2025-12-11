using Microsoft.AspNetCore.Mvc;
using CloudStorage.Models;
using CloudStorage.Services;
using CloudStorage.Data;
using Microsoft.EntityFrameworkCore;

namespace CloudStorage.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterUser([FromBody] RegisterRequest request)
        {
            if (await _context.Users.AnyAsync(u => u.email == request.email))
            {
                return BadRequest(new { message = "User with this email already exists" });
            }

            var user = new User
            {
                username = request.username,
                email = request.email,
                password = request.password,
                created_at = DateTime.UtcNow,
                api_token = Guid.NewGuid().ToString()
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            FileService.AddDefaultFiles(user.user_id, _context);

            var userResponse = new
            {
                user_id = user.user_id,
                username = user.username,
                email = user.email,
                created_at = user.created_at,
            };

            return Ok(userResponse);
        }

        [HttpPost("login")]
        public async Task<IActionResult> LoginUser([FromBody] LoginRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.email == request.email && u.password == request.password);

            if (user == null)
            {
                return BadRequest(new { message = "Invalid email or password" });
            }

            var userResponse = new
            {
                user_id = user.user_id,
                username = user.username,
                email = user.email,
                created_at = user.created_at,
            };

            return Ok(userResponse);
        }
    }

    public class RegisterRequest
    {
        public string username { get; set; }
        public string email { get; set; }
        public string password { get; set; }
    }

    public class LoginRequest
    {
        public string email { get; set; }
        public string password { get; set; }
    }
}