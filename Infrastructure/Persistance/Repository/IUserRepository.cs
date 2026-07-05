using Application.Interface;
using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistance.Repository
{
    public interface IUserRepository : IRepositoryStrategy<User>
    {
        Task<User?> GetByEmail(string email);
        
    }
}
