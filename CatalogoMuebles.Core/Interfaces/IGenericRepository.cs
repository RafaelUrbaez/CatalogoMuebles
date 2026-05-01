using CatalogoMuebles.Core.Entities;

namespace CatalogoMuebles.Core.Interfaces
{
    // The <T> means this repository can handle any class (Product, Order, etc.)
    // as long as it inherits from BaseEntity.
    public interface IGenericRepository<T> where T : BaseEntity
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);
    }
}