using HW4_MVC_EF.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace HW4_MVC_EF.Controllers
{
    public class DirectorController : Controller
    {
        private readonly DB_128040_practiceContext _context;

        public DirectorController(DB_128040_practiceContext context)
        {
            _context = context;
        }

        // GET: /Director
        // Trang liệt kê tất cả đạo diễn (All Directors)
        public async Task<IActionResult> Index()
        {
            var directors = await _context.Directors
                .OrderBy(d => d.DirectorName)
                .ToListAsync();

            return View(directors);
        }

        // GET: /Director/Info/5
        // Trang thông tin chi tiết 1 đạo diễn + danh sách phim của đạo diễn đó
        public async Task<IActionResult> Info(int id)
        {
            // Lấy đạo diễn theo id
            var director = await _context.Directors
                .FirstOrDefaultAsync(d => d.DirectorId == id);

            if (director == null)
                return NotFound();

            // Lấy phim bằng FK DirectorId (chuẩn nhất)
            var movies = await _context.Movies
                .Where(m => m.DirectorId == id)
                .OrderBy(m => m.TitleYear)
                .ToListAsync();

            var vm = new DirectorInfoViewModel
            {
                Director = director,
                Movies = movies
            };

            return View(vm);
        }
    }
}
