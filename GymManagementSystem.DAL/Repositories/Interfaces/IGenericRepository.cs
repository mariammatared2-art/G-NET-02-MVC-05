using GymManagementSystem.DAL.Data.Models;
using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Repositories.Interfaces
{
    public interface IGenericRepository<T> where T : BaseEntity , new()
    {
        Task<IEnumerable<T>> GetALLAsync(bool tracking = false, CancellationToken ct = default);
        Task<T?> GetByIdAsync(int id, CancellationToken ct = default);
        void AddAsync(T entity);
        void UpdateAsync(T entity, CancellationToken ct);
        void DeleteAsync(T entity, CancellationToken ct);
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
        Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, bool tracking = false, CancellationToken ct = default);
        Task<IEnumerable<Plan>> GetALLAsync(CancellationToken ct);
        void UpdateAsync(Plan plan);
    }
}
