using UrlShortener.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using UrlShortener.Infrastructure.Identity;

namespace UrlShortener.Infrastructure.Data
{
    public class AppDbContext: IdentityDbContext<ApplicationUser>
    {
        // Do I need this new custom user or is default use fine?
        // public DbSet<User> Users => Set<User>();
        public DbSet<ShortUrl> ShortUrls => Set<ShortUrl>();

        public AppDbContext(
            DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ShortUrl>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.OriginalUrl)
                    .IsRequired()
                    .HasMaxLength(ShortUrl.MaxOriginalUrlLength);

                entity.Property(x => x.Shortcut)
                    .IsRequired()
                    .HasMaxLength(ShortUrl.MaxShortcutLength);

                entity.Property(x => x.IsActive)
                    .IsRequired();

                entity.Property(x => x.CreatedAt)
                    .IsRequired();

                entity.Property(x => x.UpdatedAt)
                    .IsRequired();

                entity.HasIndex(x => x.Shortcut)
                    .IsUnique();

                entity.HasOne(x => x.User)
                    .WithMany(x => x.ShortUrls)
                    .HasForeignKey(x => x.UserId)
                    .IsRequired(false);
            });
        }
    }
}
