using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using BUOI7_KIEMTRAGIUAKI_VOTUQUANGHUY_2387700024.Models;

namespace BUOI7_KIEMTRAGIUAKI_VOTUQUANGHUY_2387700024.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Enrollment>()
                .HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Enrollment>()
                .HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed Categories
            builder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Công nghệ thông tin" },
                new Category { Id = 2, Name = "Kinh tế" },
                new Category { Id = 3, Name = "Ngoại ngữ" }
            );

            // Seed Courses
            builder.Entity<Course>().HasData(
                new Course { Id = 1, Name = "Lập trình C#", Credits = 3, Lecturer = "TS. Nguyễn Văn A", CategoryId = 1, Image = "/images/courses/default.jpg" },
                new Course { Id = 2, Name = "Cơ sở dữ liệu", Credits = 3, Lecturer = "ThS. Trần Thị B", CategoryId = 1, Image = "/images/courses/default.jpg" },
                new Course { Id = 3, Name = "An ninh mạng", Credits = 3, Lecturer = "TS. Lê Văn C", CategoryId = 1, Image = "/images/courses/default.jpg" },
                new Course { Id = 4, Name = "Marketing căn bản", Credits = 2, Lecturer = "ThS. Phạm Thị D", CategoryId = 2, Image = "/images/courses/default.jpg" },
                new Course { Id = 5, Name = "Tiếng Anh chuyên ngành", Credits = 2, Lecturer = "ThS. Hoàng Văn E", CategoryId = 3, Image = "/images/courses/default.jpg" },
                new Course { Id = 6, Name = "Lập trình Web", Credits = 3, Lecturer = "TS. Vũ Thị F", CategoryId = 1, Image = "/images/courses/default.jpg" },
                new Course { Id = 7, Name = "Machine Learning", Credits = 3, Lecturer = "TS. Đặng Văn G", CategoryId = 1, Image = "/images/courses/default.jpg" }
            );
        }
    }
}
