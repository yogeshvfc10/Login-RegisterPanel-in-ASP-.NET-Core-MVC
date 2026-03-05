using Microsoft.EntityFrameworkCore;

namespace Login_RegisterPanel.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Student> Students { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Schemas
            modelBuilder.HasDefaultSchema("public"); 
            modelBuilder.Entity<User>().ToTable("Users", schema: "Jwt");
            modelBuilder.Entity<Student>().ToTable("Students", schema: "Sales");
        }
    }
}
