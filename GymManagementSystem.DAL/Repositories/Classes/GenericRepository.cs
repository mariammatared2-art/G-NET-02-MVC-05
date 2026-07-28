using GymManagementSystem.DAL.Data.DbContexts;
using GymManagementSystem.DAL.Data.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Repositories.Classes
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity, new()
    {
        private readonly GymDbContext _dbContext;
        private readonly DbSet<T> _dbSet;
        public GenericRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
            _dbSet = _dbContext.Set<T>();
        }
            public async Task<IEnumerable<T>> GetALLAsync(bool tracking = false, CancellationToken ct = default)
            {
                var entyties = tracking ? _dbSet.ToListAsync(ct) : _dbSet.AsNoTracking().ToListAsync(ct);
                return await entyties;
            }

            public async Task<T?> GetByIdAsync(int id, CancellationToken ct = default)
            {
                var entity =  await _dbSet.FindAsync(id, ct);
                return  entity;
            }
            public void AddAsync(T entity)
            {
                _dbSet.Add(entity);
               
            }

            public void DeleteAsync(T entity)
            {
                _dbSet.Update(entity);
                
            }
            public void UpdateAsync(T entity)
            {
                _dbSet.Remove(entity);
            
            }

        public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbSet.AnyAsync(predicate, ct);
        }

        public async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            var result = tracking ? await _dbSet.FirstOrDefaultAsync(predicate, ct) : await _dbSet.AsNoTracking().FirstOrDefaultAsync(predicate, ct);
            return result;
        }

        public void UpdateAsync(T entity, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public void DeleteAsync(T entity, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Plan>> GetALLAsync(CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public void UpdateAsync(Plan plan)
        {
            throw new NotImplementedException();
        }
    }
}
