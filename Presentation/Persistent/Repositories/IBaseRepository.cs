using Persistent.Models;
using System.Linq.Expressions;

namespace Persistent.Repositories
{
    public interface IBaseRepository<TEntity> where TEntity : class
    {
        Task<RepositoryResult> AddAsync(TEntity entity);
        Task<RepositoryResult<TEntity?>> AlreadyExistsAsync(Expression<Func<TEntity, bool>> expression);
        Task<RepositoryResult> Deletesync(TEntity entity);
        Task<RepositoryResult<IEnumerable<TEntity>>> GetAllAsync();
        Task<RepositoryResult<TEntity?>> GetAsync(Expression<Func<TEntity, bool>> expression);
        Task<RepositoryResult> UPdateAsync(TEntity entity);
    }
}