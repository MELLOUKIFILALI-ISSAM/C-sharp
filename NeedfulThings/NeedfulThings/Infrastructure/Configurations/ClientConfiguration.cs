using BookStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStore.Infrastructure.Configurations;

public class ClientConfiguration : IEntityTypeConfiguration<Client>
{
    public void Configure(EntityTypeBuilder<Client> builder)
    {
        builder.ToTable("clients");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(c => c.LastName).HasColumnName("nom").HasMaxLength(50).IsRequired();
        builder.Property(c => c.FirstName).HasColumnName("prenom").HasMaxLength(50).IsRequired();
        builder.Property(c => c.Email).HasColumnName("email").HasMaxLength(254).IsRequired();
        builder.Property(c => c.Address).HasColumnName("adresse").HasMaxLength(200).IsRequired();
        builder.Property(c => c.PostalCode).HasColumnName("code_postal").HasMaxLength(20).IsRequired();
        builder.Property(c => c.City).HasColumnName("ville").HasMaxLength(100).IsRequired();
        builder.Property(c => c.Country).HasColumnName("pays").HasMaxLength(100).IsRequired();
        builder.Property(c => c.Phone).HasColumnName("telephone").HasMaxLength(30);

        builder.HasIndex(c => c.Email).IsUnique();
    }
}