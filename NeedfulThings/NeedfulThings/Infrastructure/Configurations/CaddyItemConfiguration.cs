using BookStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStore.Infrastructure.Configurations;

public class CaddyItemConfiguration: IEntityTypeConfiguration<CaddyItem>
{
    public void Configure(EntityTypeBuilder<CaddyItem> builder)
    {
        builder.ToTable("caddy_items", table =>
        {
            table.HasCheckConstraint("CK_caddy_items_quantity", "[quantity] > 0");
        });

        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(i => i.CaddyId).HasColumnName("caddyId").IsRequired();
        builder.Property(i => i.BookId).HasColumnName("bookId").IsRequired();
        builder.Property(i => i.Quantity).HasColumnName("quantity").IsRequired();

        builder.HasIndex(i => new { i.CaddyId, i.BookId }).IsUnique();

        builder.HasOne(i => i.Caddy)
            .WithMany(c => c.Items)
            .HasForeignKey(i => i.CaddyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(i => i.Book)
            .WithMany(b => b.CaddyItems)
            .HasForeignKey(i => i.BookId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}