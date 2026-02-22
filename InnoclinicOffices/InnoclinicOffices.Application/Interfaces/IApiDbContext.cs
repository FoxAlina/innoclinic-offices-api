using InnoclinicOffices.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace InnoclinicOffices.Application.Interfaces;

public interface IApiDbContext : IDisposable
{
    public DbSet<Office> Offices { get; }
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    public ChangeTracker ChangeTracker { get; }
}
