using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using ClinicApp.Domain.Entities.Common;

namespace ClinicApp.Application.Interfaces
{
    public interface IGenericRepository<T> where T : BaseEntity
    {

        Task<IQueryable<T>> GetAllAsync(bool tracking = true);
        Task<IQueryable<T>> GetWhereAsync(Expression<Func<T, bool>> method, bool tracking = true);
        Task<T?> GetByIdAsync(int id, bool tracking = true);
        Task<T?> GetSingleAsync(Expression<Func<T, bool>> method, bool tracking = true);
        Task<bool> AddAsync(T model);
        Task<bool> AddRangeAsync(List<T> datas);
        Task<bool> RemoveAsync(int id);
        bool Remove(T model);
        bool Update(T model);
        Task<int> SaveAsync();
    }
}