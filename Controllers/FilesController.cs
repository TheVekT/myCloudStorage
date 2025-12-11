using Microsoft.AspNetCore.Mvc;
using CloudStorage.Models;
using CloudStorage.Services;
using CloudStorage.Data;
using Microsoft.EntityFrameworkCore;

namespace CloudStorage.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FilesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateFile([FromBody] FileCreateRequest request)
        {
            var file = new StorageFile
            {
                user_id = request.user_id,
                folder_id = 1,
                file_name = request.file_name,
                file_type = request.file_type,
                file_size = request.file_size,
                created_at = DateTime.UtcNow,
                is_deleted = false,
                deleted_at = DateTime.MinValue
            };

            _context.Files.Add(file);
            await _context.SaveChangesAsync();

            return Ok(file);
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetUserFiles(int userId)
        {
            var files = await _context.Files
                .Where(f => f.user_id == userId && !f.is_deleted)
                .ToListAsync();

            return Ok(files);
        }
    }

    public class FileCreateRequest
    {
        public int user_id { get; set; }
        public string file_name { get; set; }
        public string file_type { get; set; }
        public int file_size { get; set; }
    }
}

