using Application.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistance.Repository
{
    public abstract class RepositoryBase<T> : IRepositoryStrategy<T> where T : class
    {
        protected readonly AppDbContext _context;

        public RepositoryBase(AppDbContext context)
        {
            _context = context;
        }

        public virtual async Task AddAsync(T entity, CancellationToken token) {
            await _context.Set<T>().AddAsync(entity, token);

            await _context.SaveChangesAsync(token);
        }
   
        public virtual async Task<T?> GetByIdAsync(Guid Id, CancellationToken token)
        {
           return await _context.Set<T>().FindAsync(Id, token);
        }
    }
}
