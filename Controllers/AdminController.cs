using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BUOI7_KIEMTRAGIUAKI_VOTUQUANGHUY_2387700024.Data;
using BUOI7_KIEMTRAGIUAKI_VOTUQUANGHUY_2387700024.Models;
using BUOI7_KIEMTRAGIUAKI_VOTUQUANGHUY_2387700024.ViewModels;

namespace BUOI7_KIEMTRAGIUAKI_VOTUQUANGHUY_2387700024.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public AdminController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // ── Dashboard ──────────────────────────────────────────────────
        [HttpGet("dashboard")]
        public async Task<IActionResult> Dashboard()
        {
            var vm = new DashboardViewModel
            {
                TotalCourses = await _context.Courses.CountAsync(),
                TotalStudents = (await _context.Users.ToListAsync()).Count,
                TotalEnrollments = await _context.Enrollments.CountAsync(),
                TopCourses = await _context.Courses
                    .Select(c => new CourseEnrollStat
                    {
                        CourseName = c.Name,
                        EnrollCount = c.Enrollments.Count
                    })
                    .OrderByDescending(x => x.EnrollCount)
                    .Take(5)
                    .ToListAsync()
            };
            return View(vm);
        }

        // ── Course List ────────────────────────────────────────────────
        [HttpGet("courses")]
        public async Task<IActionResult> Courses()
        {
            var courses = await _context.Courses.Include(c => c.Category).ToListAsync();
            return View(courses);
        }

        // ── Details ────────────────────────────────────────────────────
        [HttpGet("courses/details/{id}")]
        public async Task<IActionResult> Details(int id)
        {
            var course = await _context.Courses
                .Include(c => c.Category)
                .Include(c => c.Enrollments)
                .ThenInclude(e => e.User)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (course == null) return NotFound();
            return View(course);
        }

        // ── Create ─────────────────────────────────────────────────────
        [HttpGet("courses/create")]
        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name");
            return View();
        }

        [HttpPost("courses/create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Course course, IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    var uploadsDir = Path.Combine(_env.WebRootPath, "images", "courses");
                    Directory.CreateDirectory(uploadsDir);
                    var fileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
                    var filePath = Path.Combine(uploadsDir, fileName);
                    using var stream = new FileStream(filePath, FileMode.Create);
                    await imageFile.CopyToAsync(stream);
                    course.Image = "/images/courses/" + fileName;
                }
                else if (string.IsNullOrWhiteSpace(course.Image))
                {
                    course.Image = "/images/courses/default.jpg";
                }

                _context.Courses.Add(course);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Tạo học phần thành công!";
                return RedirectToAction(nameof(Courses));
            }
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", course.CategoryId);
            return View(course);
        }

        // ── Edit ───────────────────────────────────────────────────────
        [HttpGet("courses/edit/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return NotFound();
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", course.CategoryId);
            return View(course);
        }

        [HttpPost("courses/edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Course course, IFormFile? imageFile)
        {
            if (id != course.Id) return BadRequest();

            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    var uploadsDir = Path.Combine(_env.WebRootPath, "images", "courses");
                    Directory.CreateDirectory(uploadsDir);
                    var fileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
                    var filePath = Path.Combine(uploadsDir, fileName);
                    using var stream = new FileStream(filePath, FileMode.Create);
                    await imageFile.CopyToAsync(stream);
                    course.Image = "/images/courses/" + fileName;
                }

                _context.Update(course);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Cập nhật học phần thành công!";
                return RedirectToAction(nameof(Courses));
            }
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", course.CategoryId);
            return View(course);
        }

        // ── Delete ─────────────────────────────────────────────────────
        [HttpGet("courses/delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var course = await _context.Courses.Include(c => c.Category).FirstOrDefaultAsync(c => c.Id == id);
            if (course == null) return NotFound();
            return View(course);
        }

        [HttpPost("courses/delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course != null)
            {
                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Xóa học phần thành công!";
            }
            return RedirectToAction(nameof(Courses));
        }

        // ── Categories Management ──────────────────────────────────────

        [HttpGet("categories")]
        public async Task<IActionResult> Categories()
        {
            var categories = await _context.Categories.Include(c => c.Courses).ToListAsync();
            return View(categories);
        }

        [HttpGet("categories/create")]
        public IActionResult CreateCategory()
        {
            return View();
        }

        [HttpPost("categories/create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCategory(Category category)
        {
            if (ModelState.IsValid)
            {
                _context.Categories.Add(category);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Thêm danh mục thành công!";
                return RedirectToAction(nameof(Categories));
            }
            return View(category);
        }

        [HttpGet("categories/edit/{id}")]
        public async Task<IActionResult> EditCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();
            return View(category);
        }

        [HttpPost("categories/edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCategory(int id, Category category)
        {
            if (id != category.Id) return BadRequest();

            if (ModelState.IsValid)
            {
                _context.Update(category);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Cập nhật danh mục thành công!";
                return RedirectToAction(nameof(Categories));
            }
            return View(category);
        }

        [HttpGet("categories/delete/{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories.Include(c => c.Courses).FirstOrDefaultAsync(c => c.Id == id);
            if (category == null) return NotFound();
            return View(category);
        }

        [HttpPost("categories/delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCategoryConfirmed(int id)
        {
            var category = await _context.Categories.Include(c => c.Courses).FirstOrDefaultAsync(c => c.Id == id);
            if (category != null)
            {
                if (category.Courses.Any())
                {
                    TempData["Warning"] = "Không thể xóa danh mục đang có học phần!";
                    return RedirectToAction(nameof(Categories));
                }
                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Xóa danh mục thành công!";
            }
            return RedirectToAction(nameof(Categories));
        }
    }
}
