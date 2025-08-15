using Booking.Entities;
using Booking.Models;
using System.Linq.Expressions;

namespace Booking.Data.Repositories;

public interface IBookingRepository : IBaseRepository<BookingEntity>
{
    Task<RepositoryResult<IEnumerable<BookingEntity>>> GetAllAsync();
    Task<RepositoryResult<BookingEntity?>> GetAsync(Expression<Func<BookingEntity, bool>> expression);
   
}