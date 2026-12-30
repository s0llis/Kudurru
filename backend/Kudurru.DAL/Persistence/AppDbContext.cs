using Kudurru.DAL.Entities.Identity;
using Kudurru.DAL.Entities.Sites;
using Kudurru.DAL.Entities.Tables;
using Microsoft.EntityFrameworkCore;

namespace Kudurru.DAL.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    internal DbSet<Site> Sites => Set<Site>();
    internal DbSet<SiteHealth> SiteHealths => Set<SiteHealth>();
    internal DbSet<SiteOffer> SiteOffers => Set<SiteOffer>();
    internal DbSet<User> Users => Set<User>();
    internal DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    internal DbSet<Table> Tables => Set<Table>();
    internal DbSet<Sheet> Sheets => Set<Sheet>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
} 