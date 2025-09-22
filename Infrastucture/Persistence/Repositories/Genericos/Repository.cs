using Domain.Repositories.Genericos;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence.Repositories.Genericos
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly AppDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task<List<T>> GetAllAsync(CancellationToken cancellationToken) =>
            await _dbSet.ToListAsync(cancellationToken);

        public async Task<T?> GetByIdAsync(Guid id) =>
            await _dbSet.FindAsync(new object[] { id }, cancellationToken: default);

        public async Task<T> CreateAsync(T entity)
        {
            _context.ChangeTracker.Clear(); // ✅ elimina entidades rastreadas

            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<T> UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await GetByIdAsync(id);
            if (entity == null) return false;

            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<T>> GetPagedAsync(int page, int pageSize, CancellationToken token)
        {
            return await _dbSet
                .Skip(page * pageSize)
                .Take(pageSize)
                .ToListAsync(token);
        }

        public async Task<int> CountAsync(CancellationToken token)
        {
            return await _dbSet.CountAsync(token);
        }

        public IQueryable<T> AsQueryable() => _dbSet.AsQueryable();
    }
}