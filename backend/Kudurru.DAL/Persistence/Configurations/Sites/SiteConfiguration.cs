using Kudurru.DAL.Entities.Sites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kudurru.DAL.Persistence.Configurations.Sites;

public class SiteConfiguration : IEntityTypeConfiguration<Site>
{
    public void Configure(EntityTypeBuilder<Site> builder)
    {
        builder.ToTable("Sites");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Host).IsRequired().HasMaxLength(253);
        builder.Property(s => s.Niche).IsRequired(false).HasMaxLength(100);
        builder.Property(s => s.Country).IsRequired(false).HasMaxLength(100);
        builder.Property(s => s.CreatedAt).IsRequired();

        builder.HasOne(s => s.Sheet)
            .WithMany(sh => sh.Sites)
            .HasForeignKey(s => s.SheetId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}