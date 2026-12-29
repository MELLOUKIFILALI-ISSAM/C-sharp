using BookStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStore.Infrastructure.Configurations;

public class AuthorConfiguration: IEntityTypeConfiguration<Author>
{
    public void Configure(EntityTypeBuilder<Author> builder)
    {
        builder.ToTable("authors");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(a => a.LastName).HasColumnName("last_name").HasMaxLength(50).IsRequired();
        builder.Property(a => a.FirstName).HasColumnName("first_name").HasMaxLength(50).IsRequired();
        builder.Property(a => a.BirthDate).HasColumnName("birth_date").HasColumnType("date").IsRequired();
    }
}