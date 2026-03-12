using InnoclinicOffices.Domain.Common;

namespace InnoclinicOffices.Application.Interfaces.Repositories;

public interface IBaseRepository<T> where T : BaseEntity
{
    Task SaveAsync(CancellationToken cancellationToken = default);
}
