using Kudurru.DAL.Entities.Tables;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kudurru.DAL.Persistence.Configurations.Tables;

public class SheetConfiguration : IEntityTypeConfiguration<Sheet>
{
    public void Configure(EntityTypeBuilder<Sheet> builder)
    {
        builder.ToTable("Sheets");

        builder.Property(sh => sh.Name).IsRequired().HasMaxLength(100);

        builder.HasOne(sh => sh.Table)
            .WithMany(t => t.Sheets)
            .HasForeignKey(sh => sh.TableId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}