using LibraryAPI.Domain.Entities.Common;

namespace LibraryAPI.Application.Repositories
{
    public interface IWriteRepository<T> : IRepository<T> where T : BaseEntity
    {
        Task<T> AddAsync(T entity);
        Task<IEnumerable<T>> AddRangeAsync(IEnumerable<T> entities);
        Task<T> UpdateAsync(T Entity);
        bool Remove(T entity);
        bool RemoveById(Guid id);
        Task<int> SaveChangesAsync();
    }
}
