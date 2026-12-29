using BookStore.Application.Mappers;
using BookStore.Application.Services;
using BookStore.Domain.Repositories;
using BookStore.Infrastructure;
using BookStore.Infrastructure.Repositories;
using BookStore.Infrastructure.Seed;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSerilog((services, lc) =>
    lc.ReadFrom.Configuration(builder.Configuration));

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddSingleton<SubjectMapper>();
builder.Services.AddSingleton<AuthorMapper>();
builder.Services.AddSingleton<BookMapper>();
builder.Services.AddSingleton<ClientMapper>();
builder.Services.AddSingleton<CaddyMapper>();
builder.Services.AddSingleton<SellerMapper>();

builder.Services.AddScoped<SubjectService>();
builder.Services.AddScoped<AuthorService>();
builder.Services.AddScoped<BookService>();
builder.Services.AddScoped<ClientService>();
builder.Services.AddScoped<CaddyService>();
builder.Services.AddScoped<SellerService>();

var connectionString = builder.Configuration.GetConnectionString("BazaarConnection");
builder.Services.AddDbContext<BookStoreContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<ISubjectRepository, SubjectRepository>();
builder.Services.AddScoped<IAuthorRepository, AuthorRepository>();
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<ICaddyRepository, CaddyRepository>();
builder.Services.AddScoped<ISellerRepository, SellerRepository>();

var app = builder.Build();

using (IServiceScope scope = app.Services.CreateScope())
{
    BookStoreContext context = scope.ServiceProvider.GetRequiredService<BookStoreContext>();
    SeedData.Initialize(context);
}

app.UseSerilogRequestLogging();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();