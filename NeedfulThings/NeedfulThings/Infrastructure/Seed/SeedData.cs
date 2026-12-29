using System.Globalization;
using BookStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Infrastructure.Seed;

public static class SeedData
{
    public static void Initialize(BookStoreContext context)
    {
        context.Database.Migrate();

        Dictionary<int, Subject> subjects = SeedSubjects(context);
        Dictionary<int, Author> authors = SeedAuthors(context);
        Dictionary<int, Book> books = SeedBooks(context, subjects, authors);
        Dictionary<int, Client> clients = SeedClients(context);
        Dictionary<int, Seller> sellers = SeedSellers(context);
        SeedSellerItems(context, sellers, books);
        SeedCaddies(context, clients, books);
    }

    private static Dictionary<int, Subject> SeedSubjects(BookStoreContext context)
    {
        List<Subject> existing = context.Subjects.ToList();
        Dictionary<int, Subject> map = new Dictionary<int, Subject>();

        foreach (string[] row in CsvFile.Read("subjects.csv"))
        {
            int csvId = int.Parse(row[0], CultureInfo.InvariantCulture);
            string name = row[1].Trim();

            Subject? subject = FindSubject(existing, name);

            if (subject == null)
            {
                subject = new Subject();
                subject.Name = name;
                context.Subjects.Add(subject);
                existing.Add(subject);
            }

            map[csvId] = subject;
        }

        context.SaveChanges();
        return map;
    }

    private static Dictionary<int, Author> SeedAuthors(BookStoreContext context)
    {
        List<Author> existing = context.Authors.ToList();
        Dictionary<int, Author> map = new Dictionary<int, Author>();

        foreach (string[] row in CsvFile.Read("authors.csv"))
        {
            int csvId = int.Parse(row[0], CultureInfo.InvariantCulture);
            string lastName = row[1].Trim();
            string firstName = row[2].Trim();
            DateOnly birthDate = DateOnly.ParseExact(row[3].Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture);

            Author? author = FindAuthor(existing, lastName, firstName, birthDate);

            if (author == null)
            {
                author = new Author();
                author.LastName = lastName;
                author.FirstName = firstName;
                author.BirthDate = birthDate;
                context.Authors.Add(author);
                existing.Add(author);
            }

            map[csvId] = author;
        }

        context.SaveChanges();
        return map;
    }

    private static Dictionary<int, Book> SeedBooks(
        BookStoreContext context,
        Dictionary<int, Subject> subjects,
        Dictionary<int, Author> authors)
    {
        List<Book> existing = context.Books.ToList();
        Dictionary<int, Book> map = new Dictionary<int, Book>();

        foreach (string[] row in CsvFile.Read("books.csv"))
        {
            int csvId = int.Parse(row[0], CultureInfo.InvariantCulture);
            int authorCsvId = int.Parse(row[1], CultureInfo.InvariantCulture);
            int subjectCsvId = int.Parse(row[2], CultureInfo.InvariantCulture);
            string title = row[3].Trim();
            string isbn = row[4].Trim();

            Book? book = FindBook(existing, isbn);

            if (book == null)
            {
                book = new Book();
                book.Author = authors[authorCsvId];
                book.Subject = subjects[subjectCsvId];
                book.Title = title;
                book.Isbn = isbn;
                book.PageCount = int.Parse(row[5], CultureInfo.InvariantCulture);
                book.StockQuantity = int.Parse(row[6], CultureInfo.InvariantCulture);
                book.Price = decimal.Parse(row[7], CultureInfo.InvariantCulture);
                book.PublishYear = int.Parse(row[8], CultureInfo.InvariantCulture);
                context.Books.Add(book);
                existing.Add(book);
            }

            map[csvId] = book;
        }

        context.SaveChanges();
        return map;
    }

    private static Dictionary<int, Client> SeedClients(BookStoreContext context)
    {
        List<Client> existing = context.Clients.ToList();
        Dictionary<int, Client> map = new Dictionary<int, Client>();

        foreach (string[] row in CsvFile.Read("clients.csv"))
        {
            int csvId = int.Parse(row[0], CultureInfo.InvariantCulture);
            string email = row[3].Trim();

            Client? client = FindClient(existing, email);

            if (client == null)
            {
                client = new Client();
                client.LastName = row[1].Trim();
                client.FirstName = row[2].Trim();
                client.Email = email;
                client.Address = row[4].Trim();
                client.PostalCode = row[5].Trim();
                client.City = row[6].Trim();
                client.Country = row[7].Trim();

                string phone = row[8].Trim();
                if (phone.Length > 0)
                {
                    client.Phone = phone;
                }

                context.Clients.Add(client);
                existing.Add(client);
            }

            map[csvId] = client;
        }

        context.SaveChanges();
        return map;
    }

    private static Dictionary<int, Seller> SeedSellers(BookStoreContext context)
    {
        List<Seller> existing = context.Sellers.ToList();
        Dictionary<int, Seller> map = new Dictionary<int, Seller>();

        foreach (string[] row in CsvFile.Read("sellers.csv"))
        {
            int csvId = int.Parse(row[0], CultureInfo.InvariantCulture);
            string vat = row[2].Trim();

            Seller? seller = FindSeller(existing, vat);

            if (seller == null)
            {
                seller = new Seller();
                seller.Name = row[1].Trim();
                seller.Vat = vat;
                context.Sellers.Add(seller);
                existing.Add(seller);
            }

            map[csvId] = seller;
        }

        context.SaveChanges();
        return map;
    }

    private static void SeedSellerItems(
        BookStoreContext context,
        Dictionary<int, Seller> sellers,
        Dictionary<int, Book> books)
    {
        List<SellerItem> existing = context.SellerItems.ToList();

        foreach (string[] row in CsvFile.Read("seller_items.csv"))
        {
            Seller seller = sellers[int.Parse(row[0], CultureInfo.InvariantCulture)];
            Book book = books[int.Parse(row[1], CultureInfo.InvariantCulture)];

            SellerItem? item = FindSellerItem(existing, seller.Id, book.Id);

            if (item == null)
            {
                item = new SellerItem();
                item.Seller = seller;
                item.Book = book;
                item.QuantityInStock = int.Parse(row[2], CultureInfo.InvariantCulture);
                item.Price = decimal.Parse(row[3], CultureInfo.InvariantCulture);
                context.SellerItems.Add(item);
                existing.Add(item);
            }
        }

        context.SaveChanges();
    }

    private static void SeedCaddies(
        BookStoreContext context,
        Dictionary<int, Client> clients,
        Dictionary<int, Book> books)
    {
        if (context.Caddies.Any())
        {
            return;
        }

        Dictionary<int, Caddy> map = new Dictionary<int, Caddy>();

        foreach (string[] row in CsvFile.Read("caddies.csv"))
        {
            int csvId = int.Parse(row[0], CultureInfo.InvariantCulture);

            Caddy caddy = new Caddy();
            caddy.Client = clients[int.Parse(row[1], CultureInfo.InvariantCulture)];
            caddy.Date = DateTime.ParseExact(row[2].Trim(), "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            caddy.Amount = decimal.Parse(row[3], CultureInfo.InvariantCulture);
            caddy.Payed = bool.Parse(row[4].Trim());

            context.Caddies.Add(caddy);
            map[csvId] = caddy;
        }

        foreach (string[] row in CsvFile.Read("caddy_items.csv"))
        {
            Caddy caddy = map[int.Parse(row[1], CultureInfo.InvariantCulture)];

            CaddyItem item = new CaddyItem();
            item.Book = books[int.Parse(row[2], CultureInfo.InvariantCulture)];
            item.Quantity = int.Parse(row[3], CultureInfo.InvariantCulture);

            caddy.Items.Add(item);
        }

        context.SaveChanges();
    }

    private static Subject? FindSubject(List<Subject> list, string name)
    {
        foreach (Subject subject in list)
        {
            if (subject.Name == name)
            {
                return subject;
            }
        }

        return null;
    }

    private static Author? FindAuthor(List<Author> list, string lastName, string firstName, DateOnly birthDate)
    {
        foreach (Author author in list)
        {
            if (author.LastName == lastName && author.FirstName == firstName && author.BirthDate == birthDate)
            {
                return author;
            }
        }

        return null;
    }

    private static Book? FindBook(List<Book> list, string isbn)
    {
        foreach (Book book in list)
        {
            if (book.Isbn == isbn)
            {
                return book;
            }
        }

        return null;
    }

    private static Client? FindClient(List<Client> list, string email)
    {
        foreach (Client client in list)
        {
            if (client.Email == email)
            {
                return client;
            }
        }

        return null;
    }

    private static Seller? FindSeller(List<Seller> list, string vat)
    {
        foreach (Seller seller in list)
        {
            if (seller.Vat == vat)
            {
                return seller;
            }
        }

        return null;
    }

    private static SellerItem? FindSellerItem(List<SellerItem> list, int sellerId, int bookId)
    {
        foreach (SellerItem item in list)
        {
            if (item.SellerId == sellerId && item.BookId == bookId)
            {
                return item;
            }
        }

        return null;
    }
}