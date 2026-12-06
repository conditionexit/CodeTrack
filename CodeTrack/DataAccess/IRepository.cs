using CodeTrack.Domain;

namespace CodeTrack.DataAccess;

public interface IRepository<T> where T : BaseEntity
{
    Task<List<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task AddAsync(T item);
}
