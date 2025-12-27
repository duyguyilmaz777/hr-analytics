using HRAnalytics.Application.Abstractions.Data;
using HRAnalytics.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HRAnalytics.Infrastructure.Persistence.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IAppDbContext
{
    public DbSet<Employee> Employees => Set<Employee>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("public");

    var employee = modelBuilder.Entity<Employee>();
    
    employee.ToTable("Employees"); 
    
    employee.HasKey(e => e.EmpId);
    employee.Property(e => e.Salary).HasPrecision(18, 2);

    base.OnModelCreating(modelBuilder);
    }
}

