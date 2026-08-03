using System.Linq.Expressions;

namespace CollegeERP.Application.Common.Interfaces;

public interface IGenericRepository<TEntity>
    where TEntity : class
{
    Task<TEntity?> GetByIdAsync(int id);

    Task<List<TEntity>> GetAllAsync();

    Task<List<TEntity>> FindAsync(
        Expression<Func<TEntity, bool>> predicate);

    IQueryable<TEntity> AsQueryable();

    Task AddAsync(TEntity entity);

    void Update(TEntity entity);

    void Delete(TEntity entity);
}