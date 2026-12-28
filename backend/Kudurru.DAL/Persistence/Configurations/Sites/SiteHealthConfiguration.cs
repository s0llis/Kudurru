using Kudurru.DAL.Entities.Sites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kudurru.DAL.Persistence.Configurations.Sites;

public class SiteHealthConfiguration : IEntityTypeConfiguration<SiteHealth>
{
    public void Configure(EntityTypeBuilder<SiteHealth> builder)
    {
        builder.ToTable("SiteHealths");

        builder.HasKey(h => h.SiteId);

        builder.Property(h => h.Status).IsRequired().HasConversion<string>();
        builder.Property(h => h.PreviousStatus).IsRequired(false).HasConversion<string>();
        builder.Property(h => h.ErrorCount).IsRequired(false);
        builder.Property(h => h.NextCheckAt).IsRequired(false);

        builder.HasOne(h => h.Site)
            .WithOne(s => s.SiteHealth)
            .HasForeignKey<SiteHealth>(h => h.SiteId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}