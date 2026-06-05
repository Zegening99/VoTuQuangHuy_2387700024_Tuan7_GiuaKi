using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BUOI7_KIEMTRAGIUAKI_VOTUQUANGHUY_2387700024.Data;
using BUOI7_KIEMTRAGIUAKI_VOTUQUANGHUY_2387700024.Models;
using X.PagedList;

namespace BUOI7_KIEMTRAGIUAKI_VOTUQUANGHUY_2387700024.Controllers
{
    [Route("courses")]
    public class CoursesController : Controller
    {
        private readonly ApplicationDbContext _context;
        public CoursesController(ApplicationDbContext context) { _context = context; }

        [HttpGet("")]
        public async Task<IActionResult> Index(string? search, int page = 1)
        {
            int pageSize = 5;
            ViewBag.Search = search;

            var query = _context.Courses.Include(c => c.Category).AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(c => c.Name.Contains(search));

            var total = await query.CountAsync();
            var courses = await query.OrderBy(c => c.Name)
                                     .Skip((page - 1) * pageSize)
                                     .Take(pageSize)
                                     .ToListAsync();

            var pagedCourses = new StaticPagedList<Course>(courses, page, pageSize, total);

            ViewBag.Page = page;
            ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);
            ViewBag.Total = total;
            return View(pagedCourses);
        }
    }
}