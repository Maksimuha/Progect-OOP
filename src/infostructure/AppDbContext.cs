using Core;
using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace infostructure;

public class ApplicationDbContext : DbContext
{
    private readonly BDConfig _settings;

    public ApplicationDbContext(BDConfig settings)
    {
        _settings = settings;
    }

    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<Position> Positions => Set<Position>();
    public DbSet<DepartmentLocation> DepartmentLocations => Set<DepartmentLocation>();
    public DbSet<DepartmentPosition> DepartmentPositions => Set<DepartmentPosition>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }

    protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder
            .UseNpgsql(_settings.ToConnectionString())
            .LogTo(Console.WriteLine);
    }
}
