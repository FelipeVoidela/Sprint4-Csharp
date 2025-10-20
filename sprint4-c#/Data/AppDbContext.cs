using Microsoft.EntityFrameworkCore;
using sprint4_c_.Models;
using Npgsql.EntityFrameworkCore.PostgreSQL;

namespace sprint4_c_.Data;

public class AppDbContext : DbContext
{
    private readonly IConfiguration _configuration;

    public AppDbContext(DbContextOptions<AppDbContext> options, IConfiguration configuration) : base(options)
    {
        _configuration = configuration;
    }

    public DbSet<Instituicao> Instituicoes => Set<Instituicao>();
    public DbSet<Cliente> Clientes => Set<Cliente>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            var cs = _configuration.GetConnectionString("Default")
                     ?? _configuration.GetConnectionString("DefaultConnection")
                     ?? "Host=localhost;Port=5432;Username=postgres;Password=postgres;Database=sprint4_db";
            optionsBuilder.UseNpgsql(cs);
        }
    }
}
