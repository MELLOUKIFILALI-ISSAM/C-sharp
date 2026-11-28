namespace BookStore.Domain.Entities;

public class Caddy
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public DateTime Date { get; set; }
    public decimal Amount { get; set; }
    public bool Payed { get; set; }
    public Client? Client { get; set; }
    public ICollection<CaddyItem> Items { get; set; } = new List<CaddyItem>();
}