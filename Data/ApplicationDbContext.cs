using Microsoft.EntityFrameworkCore;

namespace ApiApp.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions options) :base(options)
        {
            
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Product>().ToTable("products");
            modelBuilder.Entity<User>().ToTable("users").HasKey(x => new { x.id });

            modelBuilder.Entity <UserPermission>().ToTable("UserPermissions").HasKey(x=>new { x.permissionId,x.id});

        }
    }
}
