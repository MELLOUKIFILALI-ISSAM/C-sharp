using BookStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStore.Infrastructure.Configurations;

public class BookConfiguration: IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("books", table =>
        {
            table.HasCheckConstraint("CK_books_page_count", "[page_count] > 0");
            table.HasCheckConstraint("CK_books_stock_quantity", "[stock_quantity] >= 0");
            table.HasCheckConstraint("CK_books_price", "[price] > 0");
            table.HasCheckConstraint("CK_books_publish_year", "[publish_year] >= 1450");
        });

        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(b => b.AuthorId).HasColumnName("author_id").IsRequired();
        builder.Property(b => b.SubjectId).HasColumnName("subject_id").IsRequired();
        builder.Property(b => b.Title).HasColumnName("title").HasMaxLength(200).IsRequired();
        builder.Property(b => b.Isbn).HasColumnName("isbn").HasMaxLength(13).IsFixedLength().IsUnicode(false).IsRequired();
        builder.Property(b => b.PageCount).HasColumnName("page_count").IsRequired();
        builder.Property(b => b.StockQuantity).HasColumnName("stock_quantity").IsRequired();
        builder.Property(b => b.Price).HasColumnName("price").HasPrecision(10, 2).IsRequired();
        builder.Property(b => b.PublishYear).HasColumnName("publish_year").IsRequired();

        builder.HasIndex(b => b.Isbn).IsUnique();

        builder.HasOne(b => b.Author)
            .WithMany(a => a.Books)
            .HasForeignKey(b => b.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.Subject)
            .WithMany(s => s.Books)
            .HasForeignKey(b => b.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}