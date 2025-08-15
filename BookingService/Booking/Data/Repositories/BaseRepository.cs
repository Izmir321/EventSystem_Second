using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Booking.Models;
using Booking.Entities;


namespace Booking.Data.Repositories
{
    // Generisk basrepo som implementerar ditt interface
    public abstract class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : class
    {
        protected readonly DataContext _context;
        protected readonly DbSet<TEntity> _table;

        protected BaseRepository(DataContext context)
        {
            _context = context;
            _table = _context.Set<TEntity>();
        }

        public virtual async Task<RepositoryResult<IEnumerable<TEntity>>> GetAllAsync()
        {
            try
            {
                var entities = await _table.ToListAsync();
                return new RepositoryResult<IEnumerable<TEntity>> { Success = true, Result = entities };
            }
            catch (Exception ex)
            {
                return new RepositoryResult<IEnumerable<TEntity>>
                {
                    Success = false,
                    Error = ex.Message
                };
            }
        }

        public virtual async Task<RepositoryResult<TEntity?>> GetAsync(Expression<Func<TEntity, bool>> expression)
        {
            try
            {
                var entity = await _table.FirstOrDefaultAsync(expression) ?? throw new Exception("Not Found.");
                return new RepositoryResult<TEntity?> { Success = true, Result = entity };
            }
            catch (Exception ex)
            {
                return new RepositoryResult<TEntity?>
                {
                    Success = false,
                    Error = ex.Message
                };
            }
        }

        public virtual async Task<RepositoryResult> AlreadyExistAsync(Expression<Func<TEntity, bool>> expression)
        {
            var exists = await _table.AnyAsync(expression);
            return exists
                ? new RepositoryResult { Success = true }
                : new RepositoryResult { Success = false, Error = "Not Found." };
        }

        public virtual async Task<RepositoryResult> AddAsync(TEntity entity)
        {
            try
            {
                await _table.AddAsync(entity);
                await _context.SaveChangesAsync();
                return new RepositoryResult { Success = true };
            }
            catch (Exception ex)
            {
                return new RepositoryResult
                {
                    Success = false,
                    Error = ex.Message
                };
            }
        }

        public virtual async Task<RepositoryResult> UpdateAsync(TEntity entity)
        {
            try
            {
                _table.Update(entity);
                await _context.SaveChangesAsync();
                return new RepositoryResult { Success = true };
            }
            catch (Exception ex)
            {
                return new RepositoryResult
                {
                    Success = false,
                    Error = ex.Message
                };
            }
        }

        public virtual async Task<RepositoryResult> DeleteAsync(TEntity entity)
        {
            try
            {
                _table.Remove(entity);
                await _context.SaveChangesAsync();
                return new RepositoryResult { Success = true };
            }
            catch (Exception ex)
            {
                return new RepositoryResult
                {
                    Success = false,
                    Error = ex.Message
                };
            }
        }

        public Task<RepositoryResult<BookingEntity?>> GetAsync(Expression<Func<BookingEntity, bool>> expression)
        {
            throw new NotImplementedException();
        }
    }
}
