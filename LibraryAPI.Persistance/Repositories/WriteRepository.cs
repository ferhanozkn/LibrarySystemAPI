using LibraryAPI.Application.Repositories;
using LibraryAPI.Domain.Entities.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPI.Persistence.Repositories
{
    public class WriteRepository<T> : IWriteRepository<T> where T : BaseEntity,new()
    {
        private readonly DbContext _context;
        public WriteRepository(DbContext context)
        {
            _context = context;
        }
        public DbSet<T> Table => _context.Set<T>();

        public async Task<T> AddAsync(T entity)
        {
            await Table.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<IEnumerable<T>> AddRangeAsync(IEnumerable<T> entities)
        {
            await Table.AddRangeAsync(entities);
            await _context.SaveChangesAsync();
            return entities;
        }

        public bool Remove(T entity)
        {
            EntityEntry<T> entry = Table.Remove(entity);
            return entry.State == EntityState.Deleted;
        }

        public bool RemoveById(Guid id)
        {
            var entity = Table.Find(id);
            if (entity != null)
            {
                return false;
            }
            Table.Remove(entity);
            _context.SaveChanges();
            return true; // Successfully removed
        }

        public async Task<T> UpdateAsync(T Entity)
        {
            if (Entity is null) throw new ArgumentNullException(nameof(Entity));
            if (Entity.Id == Guid.Empty) throw new ArgumentException("Id boş olamaz.", nameof(Entity));

            EntityEntry entry = Table.Update(Entity);
            entry.State = EntityState.Modified; 
         
            await _context.SaveChangesAsync();
            return Entity; // Successfully updated
        }
    }
}
