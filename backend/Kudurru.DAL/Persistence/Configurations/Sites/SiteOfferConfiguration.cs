using Kudurru.DAL.Entities.Sites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kudurru.DAL.Persistence.Configurations.Sites;

public class SiteOfferConfiguration : IEntityTypeConfiguration<SiteOffer>
{
    public void Configure(EntityTypeBuilder<SiteOffer> builder)
    {
        builder.ToTable("SiteOffers");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.Price).IsRequired();
        builder.Property(o => o.Currency).IsRequired().HasMaxLength(3);
        builder.Property(o => o.Source).IsRequired().HasMaxLength(500);

        builder.HasOne(o => o.Site)
            .WithMany(s => s.SiteOffers)
            .HasForeignKey(o => o.SiteId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}