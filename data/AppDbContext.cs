using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using SemanticKernelApp;

public class AppDbContext : DbContext
{
    public DbSet<ProductModel> Product {get; set;}

    // private readonly AppDbContext _context;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseMySql(
            "Server=localhost;Database=ProductDb;User=root;Password=adm1234",
            new MySqlServerVersion(new Version(8,0,34))
        );

    }

}