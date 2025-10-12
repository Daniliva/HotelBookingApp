using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly AppDbContext context;
        public Repository(AppDbContext context) => this.context = context;

        public virtual async Task<T?> GetByIdAsync(int id) => await context.Set<T>().FindAsync(id);
        public async Task<IEnumerable<T>> GetAllAsync() => await context.Set<T>().ToListAsync();
        public async Task AddAsync(T entity) { await context.Set<T>().AddAsync(entity); await context.SaveChangesAsync(); }
        public async Task UpdateAsync(T entity) { context.Set<T>().Update(entity); await context.SaveChangesAsync(); }
        public async Task DeleteAsync(T entity) { context.Set<T>().Remove(entity); await context.SaveChangesAsync(); }
    }
}