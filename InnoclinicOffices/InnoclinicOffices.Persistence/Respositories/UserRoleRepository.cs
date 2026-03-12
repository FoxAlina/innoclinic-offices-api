using InnoclinicOffices.Application.Interfaces;
using InnoclinicOffices.Application.Interfaces.Repositories;
using InnoclinicOffices.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InnoclinicOffices.Persistence.Respositories;

public class UserRoleRepository : BaseRepository<UserRole>, IUserRoleRepository
{
    public UserRoleRepository(IApiDbContext dbContext) : base(dbContext) { }

    public async Task<IEnumerable<UserRole>> GetAllByRoleIdAsync(Guid roleId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.UserRoles.Where(t => t.RoleId == roleId).ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<UserRole>> GetAllByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.UserRoles.Where(t => t.UserId == userId).ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<string>> GetAllRoleNamesByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.UserRoles.Join(
            _dbContext.Roles,
            ur => ur.RoleId,
            r => r.Id,
            (ur, r) => new { ur, r }).
            Where(joined => joined.ur.UserId == userId)
            .Select(joined => joined.r.RoleName)
            .ToListAsync(cancellationToken);
    }

    public async Task<UserRole?> GetByUserIdRoleNameAsync(Guid userId, string name, CancellationToken cancellationToken = default)
    {
        return await _dbContext.UserRoles.Join(
            _dbContext.Roles,
            ur => ur.RoleId,
            r => r.Id,
            (ur, r) => new { ur, r})
            .Where(joined => joined.r.RoleName == name)
            .Select(joined => joined.ur)
            .FirstOrDefaultAsync(cancellationToken);
    }

}
