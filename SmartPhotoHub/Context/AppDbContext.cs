using Microsoft.EntityFrameworkCore;
using SmartPhotoHub.Models;

namespace SmartPhotoHub.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
        public DbSet<Photo> Photos { get; set; }
        public DbSet<PhotoTag> PhotoTags { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<PhotoTag>(entity =>
            {
                entity.HasKey(pt => pt.Id);

                entity.Property(pt => pt.Name)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.HasOne(pt => pt.Photo)
                      .WithMany(p => p.Tags)
                      .HasForeignKey(pt => pt.PhotoId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Photo>(entity =>
            {
                entity.HasKey(p => p.Id);

                entity.Property(p => p.UrlPath)
                      .IsRequired();
            });
        }
    }
}
