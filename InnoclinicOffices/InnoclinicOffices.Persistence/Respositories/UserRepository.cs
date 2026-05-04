using InnoclinicOffices.Application.Interfaces;
using InnoclinicOffices.Application.Interfaces.Repositories;
using InnoclinicOffices.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InnoclinicOffices.Persistence.Respositories;

public class UserRepository : BaseRepository<User>, IUserRepository
{
    public UserRepository(IApiDbContext dbContext) : base(dbContext) { }

    public async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }

}
