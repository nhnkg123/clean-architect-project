using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;

public class AppDbContext : DbContext
{
    protected readonly IConfiguration Configuration;

    public AppDbContext(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    // public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    // {
    // }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        if (!options.IsConfigured && Configuration != null)
        {
            options.UseNpgsql(Configuration.GetConnectionString("WebApiDatabase"));
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(e =>
        {
            e.HasKey(u => u.id);
            e.HasIndex(u => u.username).IsUnique();
            e.HasIndex(u => u.email).IsUnique();
        });

        modelBuilder.Entity<Role>(e =>
        {
            e.HasKey(r => r.id);
            e.HasIndex(r => r.name).IsUnique();
        });

        modelBuilder.Entity<Permission>(e =>
        {
            e.HasKey(p => p.id);
            e.HasIndex(p => p.name).IsUnique();
        });

        modelBuilder.Entity<UserRole>(ur =>
        {
            ur.HasKey(x => new { x.userId, x.roleId });
            ur.HasOne(x => x.user).WithMany(u => u.userRoles).HasForeignKey(x => x.userId);
            ur.HasOne(x => x.role).WithMany(r => r.userRoles).HasForeignKey(x => x.roleId);
        });

        modelBuilder.Entity<RolePermission>(rp =>
        {
            rp.HasKey(x => new { x.roleId, x.permissionId });
            rp.HasOne(x => x.role).WithMany(r => r.rolePermissions).HasForeignKey(x => x.roleId);
            rp.HasOne(x => x.permission).WithMany(p => p.rolePermissions).HasForeignKey(x => x.permissionId);
        });
    }

    public DbSet<Todo> todo { get; set; }
    public DbSet<User> users { get; set; }
    public DbSet<Role> roles { get; set; }
    public DbSet<Permission> permissions { get; set; }
    public DbSet<UserRole> userRoles { get; set; }
    public DbSet<RolePermission> rolePermissions { get; set; }
}