using Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistance.Repository
{
    public class RoomRepository :RepositoryBase<Room> ,IRoomRepository
    {
        public RoomRepository(AppDbContext context) : base(context) { }
        public async Task<List<Room?>> GetAllUserRooms(Guid userId)
        {
            return await _context.Rooms.Where(r => r.Users.Any(u => u.Id == userId)).ToListAsync();
        }
    }
}
