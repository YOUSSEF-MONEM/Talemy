using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Talemy.Core.EntityInterfacesSupport;
using Talemy.Core.IRepositories;

namespace Talemy.Infrastructure.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T> where T : class, IEntity
    {
        protected readonly TalemyDbContext _context;

        public BaseRepository(TalemyDbContext context)
        {
            _context = context;
        }

        // ── Queries ───────────────────────────────────────

        public virtual async Task<T?> GetByIdAsync(int id)
        {
            return await _context.Set<T>().FindAsync(id);
        }

        public virtual async Task<IReadOnlyList<T>> GetAllAsync(
            int page = 1, int pageSize = 20)
        {
            return await _context.Set<T>()
                .AsNoTracking()
                .OrderBy(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        // ── Commands ──────────────────────────────────────

        public virtual async Task AddAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
            // مفيش SaveChanges هنا — بتتعمل من UnitOfWork
        }

        public virtual void Update(T entity)
        {
            _context.Set<T>().Update(entity);
            // EF بيعمل track للتغييرات — SaveChanges من UnitOfWork
        }

        public virtual void Delete(T entity)
        {
            _context.Set<T>().Remove(entity);
            // SaveChanges من UnitOfWork
        }
    }
}
