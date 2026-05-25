using UrlShortener.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using UrlShortener.Infrastructure.Identity;

namespace UrlShortener.Infrastructure.Data
{
    public class AppDbContext: IdentityDbContext<ApplicationUser>
    {
        public DbSet<ShortUrl> ShortUrls => Set<ShortUrl>();
        public DbSet<UrlClick> UrlClicks { get; set; }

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

                entity.Property(x => x.PasswordHash)
                    .HasMaxLength(500);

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

            modelBuilder.Entity<UrlClick>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.HasOne(x => x.ShortUrl)
                    .WithMany()
                    .HasForeignKey(x => x.ShortUrlId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.Property(x => x.UserAgent)
                .HasMaxLength(UrlClick.MaxUserAgentLength);

                entity.Property(x => x.Browser)
                    .IsRequired()
                    .HasMaxLength(UrlClick.MaxBrowserLength);

                entity.Property(x => x.DeviceType)
                    .IsRequired()
                    .HasMaxLength(UrlClick.MaxDeviceTypeLength);

                entity.Property(x => x.ClickedAt)
                    .IsRequired();
            });
        }
    }
}
