using Microsoft.EntityFrameworkCore;
using Task_2.Model;

namespace Task_2.DataAccess;

public class SalesContext:DbContext
{
    string connectionString = "Server=localhost;Database=test2;User Id=sa;Password=M0h@med!S3cure#2025;Encrypt=yes;TrustServerCertificate=true;";
    DbSet<Product>products{get;set;}
    DbSet<Customer>Customers{get;set;}
    DbSet<Store>Stores{get;set;}
    DbSet<Sale>Sales{get;set;}
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseSqlServer(connectionString);
    }
    
}