using System.Data.Common;

namespace Domain.Repositories;

public interface IGenericRepository<T> where T : class
{
    Task<T> GetById(Guid id);
    void Add(T entity);
    void Update(T entity);
}
