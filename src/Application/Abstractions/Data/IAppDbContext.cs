using HRAnalytics.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HRAnalytics.Application.Abstractions.Data;

public interface IAppDbContext
{
    DbSet<Employee> Employees { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

