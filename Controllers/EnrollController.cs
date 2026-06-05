using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BUOI7_KIEMTRAGIUAKI_VOTUQUANGHUY_2387700024.Data;
using BUOI7_KIEMTRAGIUAKI_VOTUQUANGHUY_2387700024.Models;

namespace BUOI7_KIEMTRAGIUAKI_VOTUQUANGHUY_2387700024.Controllers
{
    [Authorize(Roles = "Student")]
    [Route("enroll")]
    public class EnrollController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public EnrollController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Đăng ký học phần
        [HttpPost("add/{courseId}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Enroll(int courseId)
        {
            var userId = _userManager.GetUserId(User)!;

            var already = await _context.Enrollments
                .AnyAsync(e => e.UserId == userId && e.CourseId == courseId);

            if (!already)
            {
                _context.Enrollments.Add(new Enrollment
                {
                    UserId = userId,
                    CourseId = courseId,
                    EnrollDate = DateTime.Now
                });
                await _context.SaveChangesAsync();
                TempData["Success"] = "Đăng ký học phần thành công!";
            }
            else
            {
                TempData["Warning"] = "Bạn đã đăng ký học phần này rồi.";
            }

            return RedirectToAction("Index", "Home");
        }

        // Hủy đăng ký
        [HttpPost("cancel/{courseId}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int courseId)
        {
            var userId = _userManager.GetUserId(User)!;
            var enrollment = await _context.Enrollments
                .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == courseId);

            if (enrollment != null)
            {
                _context.Enrollments.Remove(enrollment);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Hủy đăng ký thành công!";
            }

            return RedirectToAction(nameof(MyCourses));
        }

        // Danh sách học phần đã đăng ký
        [HttpGet("my-courses")]
        public async Task<IActionResult> MyCourses()
        {
            var userId = _userManager.GetUserId(User)!;
            var enrollments = await _context.Enrollments
                .Include(e => e.Course)
                    .ThenInclude(c => c!.Category)
                .Where(e => e.UserId == userId)
                .OrderByDescending(e => e.EnrollDate)
                .ToListAsync();

            return View(enrollments);
        }
    }
}
