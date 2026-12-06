using CodeTrackPart2.Domain;

namespace CodeTrackPart2.DataAccess;

public interface IRepository<T> where T : BaseEntity
{
    Task<List<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task AddAsync(T item);
    Task AddRangeAsync(List<T> items);
}
