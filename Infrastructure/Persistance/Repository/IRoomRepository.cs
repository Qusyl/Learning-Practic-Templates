using Application.Interface;
using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistance.Repository
{
    public interface IRoomRepository : IRepositoryStrategy<Room>
    {
        Task<List<Room?>> GetAllUserRooms(Guid userId);
    }
}