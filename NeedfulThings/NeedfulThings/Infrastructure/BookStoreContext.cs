using BookStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Infrastructure;

public class BookStoreContext(DbContextOptions<BookStoreContext> options) : DbContext(options)
{
    public DbSet<Subject> Subjects { get; set; } = null!;
    public DbSet<Author> Authors { get; set; } = null!;
    public DbSet<Book> Books { get; set; } = null!;
    public DbSet<Client> Clients { get; set; } = null!;
    public DbSet<Caddy> Caddies { get; set; } = null!;
    public DbSet<CaddyItem> CaddyItems { get; set; } = null!;
    public DbSet<Seller> Sellers { get; set; } = null!;
    public DbSet<SellerItem> SellerItems { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BookStoreContext).Assembly);
    }
}