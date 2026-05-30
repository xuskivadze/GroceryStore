using GroceryStore.Entities;

namespace GroceryStore.Interfaces
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        Task<List<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);

        Task<(List<T> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize, params System.Linq.Expressions.Expression<Func<T, object>>[] includeProperties);
    }
}