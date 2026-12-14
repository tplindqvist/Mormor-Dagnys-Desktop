using Microsoft.EntityFrameworkCore;
using MormorDagnys.Core.Entities;

namespace MormorDagnys.Infrastructure.Data;

public class MormorDagnysDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Address> Addresses { get; set; }
    public DbSet<City> Cities { get; set; }
    public DbSet<Ingredient> Ingredients { get; set; }
    public DbSet<PostalCode> PostalCodes { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Purchase> Purchases { get; set; }
    public DbSet<Recipe> Recipes { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
}