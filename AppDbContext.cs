using Microsoft.EntityFrameworkCore;

namespace QuanLySinhVien
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Class> Classes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=QuanLySinhVien_T5DB;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Class>().HasData(
                new Class { Id = 1, ClassName = "24DTHC1" },
                new Class { Id = 2, ClassName = "24DTHC2" },
                new Class { Id = 3, ClassName = "24DTHC3" },
                new Class { Id = 4, ClassName = "24DTHC4" }
            );
        }
    }
}
