using BookStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStore.Infrastructure.Configurations;

public class SellerItemConfiguration: IEntityTypeConfiguration<SellerItem>
{
    public void Configure(EntityTypeBuilder<SellerItem> builder)
    {
        builder.ToTable("seller_items", table =>
        {
            table.HasCheckConstraint("CK_seller_items_quantity_in_stock", "[quantity_in_stock] >= 0");
            table.HasCheckConstraint("CK_seller_items_price", "[price] > 0");
        });

        builder.HasKey(si => new { si.SellerId, si.BookId });
        builder.Property(si => si.SellerId).HasColumnName("sellerId");
        builder.Property(si => si.BookId).HasColumnName("bookId");
        builder.Property(si => si.QuantityInStock).HasColumnName("quantity_in_stock").IsRequired();
        builder.Property(si => si.Price).HasColumnName("price").HasPrecision(10, 2).IsRequired();

        builder.HasOne(si => si.Seller)
            .WithMany(s => s.SellerItems)
            .HasForeignKey(si => si.SellerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(si => si.Book)
            .WithMany(b => b.SellerItems)
            .HasForeignKey(si => si.BookId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}