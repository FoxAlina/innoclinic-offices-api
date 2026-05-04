namespace InnoclinicOffices.Application.Interfaces.Repositories;

using InnoclinicOffices.Domain.Entities;

public interface IUserRepository : IBaseRepository<User>
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
}
