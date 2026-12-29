using BookStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStore.Infrastructure.Configurations;

public class CaddyConfiguration: IEntityTypeConfiguration<Caddy>
{
    public void Configure(EntityTypeBuilder<Caddy> builder)
    {
        builder.ToTable("caddies", table =>
        {
            table.HasCheckConstraint("CK_caddies_amount", "[amount] >= 0");
        });

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(c => c.ClientId).HasColumnName("clientId").IsRequired();
        builder.Property(c => c.Date).HasColumnName("date").IsRequired();
        builder.Property(c => c.Amount).HasColumnName("amount").HasPrecision(10, 2).IsRequired();
        builder.Property(c => c.Payed).HasColumnName("payed").HasDefaultValue(false).IsRequired();

        builder.HasIndex(c => new { c.ClientId, c.Date });

        builder.HasOne(c => c.Client)
            .WithMany(cl => cl.Caddies)
            .HasForeignKey(c => c.ClientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}