using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
public class AppDbContext : DbContext
{
    // public DbSet<Todo> Todos => Set<Todo>();

    // public AppDbContext(DbContextOptions<AppDbContext> options)
    //     : base(options) { }
    protected readonly IConfiguration Configuration;

    public AppDbContext(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseNpgsql(Configuration.GetConnectionString("WebApiDatabase"));
    }

    public DbSet<Todo> todo { get; set; }
}