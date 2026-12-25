using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using _89244020158_DuongThiKimOanh.Models;

namespace _89244020158_DuongThiKimOanh.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
{
    public DbSet<Movie> Movies { get; set; }
    public DbSet<Genre> Genres { get; set; }
    public DbSet<ChiTietHoaDon> ChiTietHoaDons { get; set; }
    public DbSet<HoaDon> HoaDons { get; set; }
    public DbSet<ShippingDetail> ShippingDetails { get; set; }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<IdentityUser>())
        {
            if (entry.State == EntityState.Added && !entry.Entity.EmailConfirmed)
            {
                entry.Entity.EmailConfirmed = true;
            }
        }
        return base.SaveChangesAsync(cancellationToken);
    }
}
