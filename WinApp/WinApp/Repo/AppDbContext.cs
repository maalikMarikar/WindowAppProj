using Microsoft.EntityFrameworkCore;
using WinApp.DTO;

namespace WinApp.Repo;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            var connectionString = "Data Source=DESKTOP-UHOMAFS;Initial Catalog=SkillsInternationalDB;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Application Name=\"MyDB\";Command Timeout=0";
            
            optionsBuilder.UseSqlServer(connectionString);
        }
    }

    // Example DbSet
    public DbSet<Person> Users { get; set; } 
}

