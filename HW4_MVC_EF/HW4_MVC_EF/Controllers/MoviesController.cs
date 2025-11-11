using HW4_MVC_EF.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace HW4_MVC_EF.Controllers
{
    public class MoviesController : Controller
    {
        private readonly DB_128040_practiceContext _context;
        public MoviesController(DB_128040_practiceContext context) => _context = context;

        // GET: /Movies
        // Bảng All Movies giống hình
        public async Task<IActionResult> Index()
        {
            var movies = await _context.Movies
                .OrderBy(m => m.MovieTitle)
                .ToListAsync();

            return View(movies);
        }

        // GET: /Movies/Top
        // Top Movies: lấy top 10 theo điểm (ưu tiên ImdbScore), fallback theo Gross
        public async Task<IActionResult> Top()
        {
            var movies = await _context.Movies
                .OrderByDescending(m => m.ImdbScore ?? 0)
                .ThenByDescending(m => m.Gross ?? 0)
                .Take(10)
                .ToListAsync();

            return View(movies);
        }
    }
}
