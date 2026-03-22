using DEMO3.Models;
using Microsoft.EntityFrameworkCore;

namespace DEMO3.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Category> Categories { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Thêm dữ liệu mẫu cho bảng Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Công nghệ thông tin" },
                new Category { CategoryId = 2, CategoryName = "Kinh tế - Kỹ năng" },
                new Category { CategoryId = 3, CategoryName = "Ngoại ngữ" }
            );
        }
    }
}
