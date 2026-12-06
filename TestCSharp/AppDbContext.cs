using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TestCSharp.Models;

namespace TestCSharp.Data;

public class AppDbContext : DbContext
{
    public DbSet<Produto> Produtos { get; set; }
    public DbSet<Categoria> Categorias { get; set; }
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Pedido> Pedidos { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Lê o arquivo appsettings.json da pasta atual
        IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        // Pega a string de conexão pelo nome "OracleFiap"
        string? connectionString = configuration.GetConnectionString("OracleFiap");
        optionsBuilder.UseOracle(connectionString);
    }
}