using System.Data;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace eCommerce.Infrastructure.DbContext;

public class DapperDbContext 
{
    private readonly IConfiguration _configuration;
    private readonly IDbConnection _connection;
    
    public DapperDbContext(IConfiguration configuration) 
    {
        _configuration = configuration;
        string? connectionString = _configuration.GetConnectionString("PostgresConnection");

            _connection = new NpgsqlConnection(connectionString);
    }

    public IDbConnection DbConnection => _connection;

        // public DbSet<Product> Products { get; set; }
    // public DbSet<Category> Categories { get; set; }
    // public DbSet<Order> Orders { get; set; }
    // public DbSet<OrderItem> OrderItems { get; set; }

}