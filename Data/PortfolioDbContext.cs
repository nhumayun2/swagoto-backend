using Microsoft.EntityFrameworkCore;
using SwagotoPortfolio.Api.Models;

namespace SwagotoPortfolio.Api.Data;

public sealed class PortfolioDbContext(DbContextOptions<PortfolioDbContext> options) : DbContext(options)
{
    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();
    public DbSet<SiteProfile> SiteProfiles => Set<SiteProfile>();
    public DbSet<ProjectItem> Projects => Set<ProjectItem>();
    public DbSet<StoryboardAct> StoryboardActs => Set<StoryboardAct>();
    public DbSet<CraftItem> CraftItems => Set<CraftItem>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AdminUser>(e =>
        {
            e.HasIndex(x => x.Username).IsUnique();
        });

        modelBuilder.Entity<ProjectItem>(e =>
        {
            e.HasIndex(x => x.Slug).IsUnique();
        });
    }
}
