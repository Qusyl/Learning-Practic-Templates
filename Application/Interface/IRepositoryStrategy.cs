using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interface
{
    public interface IRepositoryStrategy<T> where T : class
    {
        Task<T?> GetByIdAsync(Guid Id, CancellationToken token);

        Task AddAsync(T entity, CancellationToken token);

    }
}
