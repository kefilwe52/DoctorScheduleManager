using DoctorScheduleManager.Entities;
using System.Linq.Expressions;

namespace DoctorScheduleManager.Repository
{
    public interface IGenericRepository<T> where T : class, IEntity<int>
    {
        Task<IEnumerable<T>> GetAllAsync();

        Task<IEnumerable<T>> FindByAsync(Expression<Func<T, bool>> predicate);

        Task<T> FindOneAsync(Expression<Func<T, bool>> predicate);

        Task<T> AddAsync(T entity);

        void Update(T entity);

        void Delete(T entity);
    }
}